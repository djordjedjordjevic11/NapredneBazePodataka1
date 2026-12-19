using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class SessionRepository
{
    private readonly IDatabase _database;
    public SessionRepository(IConnectionMultiplexer redis)
    {
        _database=redis.GetDatabase();
    }
    public async Task CreateAsync(string token, int userId, TimeSpan ttl)
    {
        await _database.StringSetAsync($"session:{token}", userId, ttl);
    }
    public async Task<int?> GetUserByIdAsync(string token)
    {
        var value=await _database.StringGetAsync($"session:{token}");
        return value.IsNullOrEmpty?null:(int)value;
    }
    public async Task ExtendAsync(string token, TimeSpan ttl)
    {
        await _database.KeyExpireAsync($"session:{token}", ttl);
    }
    public async Task DeleteAsync(string token)
    {
        await _database.KeyDeleteAsync($"session:{token}");
    }
}