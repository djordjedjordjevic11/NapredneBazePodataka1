using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class CategoryRepository
{
    private readonly IDatabase _database;
    public CategoryRepository(IConnectionMultiplexer redis)
    {
        _database=redis.GetDatabase();
    }
    public async Task AddWordAsync(string category, string word)
    {
        var key=$"categories:{category.ToLower()}";
        await _database.SetAddAsync(key, word.ToLower());
    }
    public async Task AddWordsAsync(string category, List<string> words)
    {
        var key=$"categories:{category.ToLower()}";
        var values=words.Select(word=>(RedisValue)word.ToLower()).ToArray();

        await _database.SetAddAsync(key, values);
    }
    public async Task <bool> IsValidWordAsync(string category, string word)
    {
        var key=$"categories:{category.ToLower()}";
        
        return await _database.SetContainsAsync(key, word);
    }
    public async Task<List<string>> GetAllWordsAsync(string category)
    {
        var key=$"categories:{category.ToLower()}";
        var words=await _database.SetMembersAsync(key);

        return words.Select(word=>word.ToString()).ToList();
    }
    public async Task<long>GetWordCountAsync(string category)
    {
        var key=$"categories:{category.ToLower()}";
        return await _database.SetLengthAsync(key);
    }
    public async Task<bool>DeleteWordAsync(string category, string word)
    {
        var key=$"categories:{category.ToLower()}";
        return await _database.SetRemoveAsync(key, word);
    }
}