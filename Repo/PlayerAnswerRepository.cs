using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class PlayerAnswerRepository
{
    private readonly IDatabase _database;
    public PlayerAnswerRepository(IConnectionMultiplexer redis)
    {
        _database=redis.GetDatabase();
    }
}