
using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class CategoryRepository
{
    private readonly IDatabase _database;

    public CategoryRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task AddWordAsync(string category, string word)
    {
        var key = $"categories:{category.Trim().ToLowerInvariant()}";
        await _database.SetAddAsync(key, word.Trim().ToLowerInvariant());
    }

    public async Task AddWordsAsync(string category, List<string> words)
    {
        var key = $"categories:{category.Trim().ToLowerInvariant()}";

        var values = words
            .Select(word => (RedisValue)word.Trim().ToLowerInvariant())
            .ToArray();

        await _database.SetAddAsync(key, values);
    }

    public async Task<bool> IsValidWordAsync(string category, string word)
    {
        var key = $"categories:{category.Trim().ToLowerInvariant()}";

        return await _database.SetContainsAsync(
            key, word.Trim().ToLowerInvariant());
    }

    public async Task<List<string>> GetAllWordsAsync(string category)
    {
        var key = $"categories:{category.Trim().ToLowerInvariant()}";
        var words = await _database.SetMembersAsync(key);

        return words.Select(word => word.ToString()).ToList();
    }

    public async Task<long> GetWordCountAsync(string category)
    {
        var key = $"categories:{category.Trim().ToLowerInvariant()}";

        return await _database.SetLengthAsync(key);
    }

    public async Task<bool> DeleteWordAsync(string category, string word)
    {
        var key = $"categories:{category.Trim().ToLowerInvariant()}";

        return await _database.SetRemoveAsync(
            key, word.Trim().ToLowerInvariant());
    }
}
