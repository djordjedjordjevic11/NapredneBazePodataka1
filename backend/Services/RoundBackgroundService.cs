
using NapredneBazePodataka1.Repo;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace NapredneBazePodataka1.Services;

public class RoundBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<RoundBackgroundService> _logger;

    public RoundBackgroundService(
        IServiceScopeFactory scopeFactory,
        ILogger<RoundBackgroundService> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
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
