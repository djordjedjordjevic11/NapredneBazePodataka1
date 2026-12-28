
using NapredneBazePodataka1.Repo;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.SignalR;
using NapredneBazePodataka1.Hubs;

namespace NapredneBazePodataka1.Services;

public class RoundBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RoundBackgroundService> _logger;
    private readonly IHubContext<GameHub> _hubContext;

    public RoundBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<RoundBackgroundService> logger,
        IHubContext<GameHub> hubContext)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
        _hubContext = hubContext;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();

                var roundRepository = scope.ServiceProvider
                    .GetRequiredService<GameRoundRepository>();

                var scoringService = scope.ServiceProvider
                    .GetRequiredService<ScoringService>();

                var scoringRepository = scope.ServiceProvider
                    .GetRequiredService<ScoringRepository>();

                var gameRoundService = scope.ServiceProvider
                    .GetRequiredService<GameRoundService>();

                var gameService = scope.ServiceProvider
                    .GetRequiredService<GameService>();

                var stoppingRounds =
                    await roundRepository.GetStoppingRoundsAsync();

                foreach (var round in stoppingRounds)
                {
                    bool finished =
                        await roundRepository.TryFinishRoundAsync(
                            round.GameID,
                            round.RoundNumber);

                    if (!finished)
                        continue;

                    bool scored = await scoringService.ScoreRoundAsync(
                        round.GameID,
                        round.RoundNumber);

                    if (!scored)
                        continue;

                    // Obaveštavamo igrače da je runda završena.
                    await _hubContext.Clients
                        .Group($"game_{round.GameID}")
                        .SendAsync("RoundFinished", new
                        {
                            gameID = round.GameID,
                            roundNumber = round.RoundNumber,
                            message = "Vreme je isteklo! Runda je završena."
                        }, stoppingToken);

                    // Učitavamo najnoviju rang-listu iz Redis-a.
                    var gameRoom =
                        await gameService.GetGameRoomAsync(round.GameID);

                    await _hubContext.Clients
                        .Group($"game_{round.GameID}")
                        .SendAsync("LeaderboardUpdated", new
                        {
                            gameID = round.GameID,
                            players = gameRoom.Players
                        }, stoppingToken);

                    _logger.LogInformation(
                        "Rang-lista ažurirana za partiju {GameID}.",
                        round.GameID);

                    // Proveravamo da li postoji pobednik.
                    bool hasWinner =
                        await scoringRepository.HasWinnerAsync(round.GameID);

                    if (hasWinner)
                    {
                        var winner = gameRoom.Players
                            .OrderByDescending(p => p.Points)
                            .FirstOrDefault(p => p.Points >= 100);

                        if (winner != null)
                        {
                            await _hubContext.Clients
                                .Group($"game_{round.GameID}")
                                .SendAsync("GameFinished", new
                                {
                                    gameID = round.GameID,
                                    winnerID = winner.UserID,
                                    winnerUserName = winner.UserName,
                                    winnerName = winner.Name,
                                    winnerLastName = winner.LastName,
                                    points = winner.Points,
                                    message = $"Pobednik je {winner.UserName}!"
                                }, stoppingToken);

                            _logger.LogInformation(
                                "Pobednik partije {GameID} je {WinnerName} sa {Points} bodova.",
                                round.GameID,
                                winner.UserName,
                                winner.Points);
                        }

                        // Ne pokrećemo novu rundu ako postoji pobednik.
                        continue;
                    }

                    // Ako nema pobednika, pokrećemo sledeću rundu.
                    var nextRound =
                        await gameRoundService.CreateNextRoundAsync(
                            round.GameID);

                    await _hubContext.Clients
                        .Group($"game_{round.GameID}")
                        .SendAsync("NewRound", new
                        {
                            gameID = nextRound.GameID,
                            roundID = nextRound.RoundID,
                            roundNumber = nextRound.RoundNumber,
                            letter = nextRound.Letter,
                            status = nextRound.Status,
                            message = "Nova runda je počela!"
                        }, stoppingToken);

                    _logger.LogInformation(
                        "Nova runda {RoundNumber}, igra {GameID}, slovo {Letter}.",
                        nextRound.RoundNumber,
                        nextRound.GameID,
                        nextRound.Letter);
                }
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Greška prilikom automatskog završavanja rundi.");
            }

            await Task.Delay(1000, stoppingToken);
        }
    }
}
