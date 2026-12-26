
using NapredneBazePodataka1.Repo;
using Microsoft.Extensions.DependencyInjection;

namespace NapredneBazePodataka1.Services;

public class StopRoundWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;

    public StopRoundWorker(IServiceScopeFactory scopeFactory)
    {
        _scopeFactory = scopeFactory;
    }

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            using (var scope = _scopeFactory.CreateScope())
            {
                var gameRoundRepository = scope.ServiceProvider
                    .GetRequiredService<GameRoundRepository>();

                var scoringService = scope.ServiceProvider
                    .GetRequiredService<ScoringService>();

                var rounds = await gameRoundRepository.GetStoppingRoundsAsync();

                foreach (var round in rounds)
                {
                    bool finished = await gameRoundRepository.TryFinishRoundAsync(
                        round.GameID, round.RoundNumber);

                    if (finished)
                    {
                        await scoringService.ScoreRoundAsync(
                            round.GameID, round.RoundNumber);
                    }
                }
            }

            await Task.Delay(1000, stoppingToken);
        }
    }
}
