using System.Text.Json;
using NapredneBazePodataka1.Models;
using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class PlayerAnswerRepository
{
    private readonly IDatabase _database;
    public PlayerAnswerRepository(IConnectionMultiplexer redis)
    {
        _database=redis.GetDatabase();
    }
    public async Task<bool>SaveAsync(PlayerAnswers answer)
    {
        string gameKey=$"game:{answer.GameID}";
        string answersKey=$"game:{answer.GameID}:answers";

        string value=JsonSerializer.Serialize(answer);

        string script=@"
            if redis.call('HGET', KEYS[1], 'status')~='Playing' then
               return 0
            end

            if redis.call('SISMEMBER', KEYS[2], ARGV[1])==0 then
               return -1
            end

            redis.call('HSET', KEYS[3], ARGV[1], ARGV[2])

            return 1
        ";
        var result=await _database.ScriptEvaluateAsync(script, new RedisKey[]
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
        return (int)result==1;
    }
}