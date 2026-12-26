using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class ScoringRepository
{
    private readonly IDatabase _database;
    public ScoringRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }

    public async Task<bool> IsRoundScoredAsync(int gameID, int roundID)
    {
        string key = $"game:{gameID}:round:{roundID}:scored";
        return await _database.KeyExistsAsync(key);
    }
    public async Task AddScoreAsync(int gameID, int userID, int points)
    {
        string key = $"game:{gameID}:scores";

        await _database.SortedSetIncrementAsync(key, userID, points);
    }
    public async Task<bool> MarkRoundAsScoredAsync(int gameID, int roundID)
    {
        string key = $"game:{gameID}:round:{roundID}:scored";

        return await _database.StringSetAsync(
            key, "1", when: When.NotExists);
    }
    public async Task<Dictionary<int, int>> GetScoreAsync(int gameID)
    {
        string key = $"game:{gameID}:scores";
        var entries = await _database.SortedSetRangeByRankWithScoresAsync(key, order: Order.Descending);
        Dictionary<int, int> scores = new Dictionary<int, int>();
        foreach (var entry in entries)
        {
            scores[(int)entry.Element] = (int)entry.Score;
        }
        return scores;
    }
    public async Task<int> GetPlayerScoreAsync(int gameID, int userID)
    {
        string key = $"game:{gameID}:scores";
        var score = await _database.SortedSetScoreAsync(key, userID);
        return score.HasValue ? (int)score.Value : 0;
    }
    public async Task<bool> SaveRoundScoresAsync(int gameID, int roundID, Dictionary<int, int> scores)
    {
        string scoresKey = $"game:{gameID}:scores";
        string scoredKey = $"game:{gameID}:round:{roundID}:scored";
        string gameKey = $"game:{gameID}";

        string script = @"
        if redis.call('EXISTS', KEYS[2]) == 1 then
            return 0
        end

        if redis.call('EXISTS', KEYS[3]) == 0 then
            return 0
        end

        if redis.call('HGET', KEYS[3], 'status') ~= 'Playing' then
            return 0
        end

        for i = 1, #ARGV, 2 do
            redis.call('ZINCRBY', KEYS[1], ARGV[i + 1], ARGV[i])
        end

        local winner = redis.call(
            'ZREVRANGE', KEYS[1], 0, 0, 'WITHSCORES'
        )

        if #winner > 0 and tonumber(winner[2]) >= 100 then
            redis.call('HSET', KEYS[3], 'status', 'Finished')
        end

        redis.call('SET', KEYS[2], '1')

        return 1
    ";

        List<RedisValue> values = new List<RedisValue>();

        foreach (var score in scores)
        {
            values.Add(score.Key);
            values.Add(score.Value);
        }

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[] { scoresKey, scoredKey, gameKey },
            values.ToArray());

        return (int)result == 1;
    }
    public async Task<bool> HasWinnerAsync(int gameID)
    {
        string key = $"game:{gameID}:scores";

        var entries = await _database.SortedSetRangeByRankWithScoresAsync(key, 0, 0, Order.Descending);

        return entries.Length > 0 && entries[0].Score >= 100;
    }
}