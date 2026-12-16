using System.Text.Json;
using NapredneBazePodataka1.Models;
using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class PlayerAnswerRepository
{
    private readonly IDatabase _database;
    public PlayerAnswerRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }
    public async Task<int> SaveAsync(PlayerAnswers answer)
    {
        string gameKey = $"game:{answer.GameID}";
        string answersKey = $"game:{answer.GameID}:answers";

        string value = JsonSerializer.Serialize(answer);

        string script = @"
                if redis.call('EXISTS', KEYS[1])==0 then
                return -2
                end 
                
                if redis.call('HGET', KEYS[1], 'status')~='Playing' then
                return 0
                end

                if redis.call('SISMEMBER', KEYS[2], ARGV[1])==0 then
                return -1
                end

                redis.call('HSET', KEYS[3], ARGV[1], ARGV[2])

                return 1
            ";
        var result = await _database.ScriptEvaluateAsync(script, new RedisKey[]
        {
                gameKey,
                $"game:{answer.GameID}:players",
                answersKey
        },
        new RedisValue[]
        {
                answer.UserID,
                value
        });
        return (int)result;
    }
    public async Task<List<PlayerAnswers>> GetAllByGameAsync(int gameID)
    {
        string key = $"game:{gameID}:answers";
        var entries = await _database.HashGetAllAsync(key);
        List<PlayerAnswers> answers = new List<PlayerAnswers>();
        foreach (var entry in entries)
        {
            var answer = JsonSerializer.Deserialize<PlayerAnswers>(entry.Value!);
            if (answer != null)
            {
                answers.Add(answer);
            }
        }
        return answers;
    }
    public async Task<int> StopGameAsync(int gameID, int userID, string expectedAnswerJson)
    {
        string script = @"
            if redis.call('EXISTS', KEYS[1])==0 then
               return -1
            end

            if redis.call('HGET', KEYS[1], 'status')~='Playing' then
               return -2
            end

            if redis.call('SISMEMBER', KEYS[2], ARGV[1])==0 then
               return -3
            end

            local answer = redis.call('HGET', KEYS[3], ARGV[1])

            if not answer then
               return -4
            end
 
           if answer ~= ARGV[2] then
              return -5
           end

           redis.call('HSET', KEYS[1], 'status', 'Scoring')
           redis.call('HSET', KEYS[1], 'stoppedBy', ARGV[1])
 
          return 1";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
                    $"game:{gameID}",
                    $"game:{gameID}:players",
                    $"game:{gameID}:answers"
            },
            new RedisValue[]
            {
                    userID,
                    expectedAnswerJson
            });
        return (int)result;
    }
    public async Task DeleteAnswerAsync(int gameID)
    {
        await _database.KeyDeleteAsync($"game:{gameID}:answers");
    }
    public async Task<string?> GetAnswerJsonAsync(int gameID, int userID)
    {
        var answer = await _database.HashGetAsync($"game:{gameID}:answers", userID);
        if (!answer.HasValue)
        {
            return null;
        }
        return answer.ToString();
    }
}