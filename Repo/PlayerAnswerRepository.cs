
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
        string roundKey = $"game:{answer.GameID}:round:{answer.RoundID}";
        string answersKey = $"game:{answer.GameID}:round:{answer.RoundID}:answers";

        string value = JsonSerializer.Serialize(answer);

        string script = @"
            if redis.call('EXISTS', KEYS[1]) == 0 then
                return -2
            end

            if redis.call('HGET', KEYS[1], 'status') ~= 'Playing' then
                return 0
            end

            if redis.call('EXISTS', KEYS[3]) == 0 then
                return -3
            end

            if redis.call('HGET', KEYS[3], 'status') ~= 'Playing' then
                return -4
            end

            if redis.call('SISMEMBER', KEYS[2], ARGV[1]) == 0 then
                return -1
            end

            redis.call('HSET', KEYS[4], ARGV[1], ARGV[2])

            return 1
        ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
                gameKey,
                $"game:{answer.GameID}:players",
                roundKey,
                answersKey
            },
            new RedisValue[]
            {
                answer.UserID,
                value
            });

        return (int)result;
    }

    public async Task<List<PlayerAnswers>> GetAllByRoundAsync(
        int gameID, int roundID)
    {
        string key = $"game:{gameID}:round:{roundID}:answers";

        var entries = await _database.HashGetAllAsync(key);

        List<PlayerAnswers> answers = new List<PlayerAnswers>();

        foreach (var entry in entries)
        {
            var answer = JsonSerializer.Deserialize<PlayerAnswers>(
                entry.Value.ToString());

            if (answer != null)
            {
                answers.Add(answer);
            }
        }

        return answers;
    }

    public async Task<string?> GetAnswerJsonAsync(
        int gameID, int roundID, int userID)
    {
        var answer = await _database.HashGetAsync(
            $"game:{gameID}:round:{roundID}:answers",
            userID);

        if (!answer.HasValue)
        {
            return null;
        }

        return answer.ToString();
    }

    public async Task<int> StopRoundAsync(
        int gameID, int roundID, int userID, string expectedAnswerJson)
    {
        string script = @"
            if redis.call('EXISTS', KEYS[1]) == 0 then
                return -1
            end

            if redis.call('HGET', KEYS[1], 'status') ~= 'Playing' then
                return -2
            end

            if redis.call('EXISTS', KEYS[3]) == 0 then
                return -3
            end

            if redis.call('HGET', KEYS[3], 'status') ~= 'Playing' then
                return -4
            end

            if redis.call('SISMEMBER', KEYS[2], ARGV[1]) == 0 then
                return -5
            end

            local answer = redis.call('HGET', KEYS[4], ARGV[1])

            if not answer then
                return -6
            end

            if answer ~= ARGV[2] then
                return -7
            end

            redis.call('HSET', KEYS[3],
                'status', 'Finished',
                'finishedAt', ARGV[3],
                'stoppedBy', ARGV[1])

            return 1
        ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
                $"game:{gameID}",
                $"game:{gameID}:players",
                $"game:{gameID}:round:{roundID}",
                $"game:{gameID}:round:{roundID}:answers"
            },
            new RedisValue[]
            {
                userID,
                expectedAnswerJson,
                DateTime.UtcNow.ToString("O")
            });

        return (int)result;
    }

    public async Task DeleteAnswersAsync(int gameID, int roundID)
    {
        await _database.KeyDeleteAsync(
            $"game:{gameID}:round:{roundID}:answers");
    }
}
