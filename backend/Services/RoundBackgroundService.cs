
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
        ILogger<RoundBackgroundService> logger, IHubContext<GameHub> hubContext)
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

                var stoppingRounds =
                    await roundRepository.GetStoppingRoundsAsync();

                foreach (var round in stoppingRounds)
                {
                    bool finished = await roundRepository.TryFinishRoundAsync(
                        round.GameID,
                        round.RoundNumber);

                    if (finished)
                    {
                        bool scored = await scoringService.ScoreRoundAsync(
                            round.GameID,
                            round.RoundNumber);

                        if (scored)
                        {
                            await _hubContext.Clients
    .Group($"game_{round.GameID}")
    .SendAsync("RoundFinished", new
    {
        gameID = round.GameID,
        roundNumber = round.RoundNumber,
        message = "Vreme je isteklo! Runda je završena."
    });

                            _logger.LogInformation(
                                "Runda {RoundNumber} igre {GameID} je završena i bodovana.",
                                round.RoundNumber,
                                round.GameID);
                        }
                    }
                }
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
