using NapredneBazePodataka1.Models;
using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class GameRoundRepository
{
    private readonly IDatabase _database;
    public GameRoundRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }
    public async Task<GameRound> CreateRoundAsync(GameRound round)
    {
        var roundKey = $"game:{round.GameID}:round:{round.RoundNumber}";
        var roundsKey = $"game:{round.GameID}:rounds";
        var usedLettersKey = $"game:{round.GameID}:usedLetters";

        string script = @"
        if redis.call('EXISTS', KEYS[1]) == 1 then
            return -1
        end

        if redis.call('SISMEMBER', KEYS[3], ARGV[1]) == 1 then
            return -2
        end

        redis.call('HSET', KEYS[1],
            'roundID', ARGV[2],
            'gameID', ARGV[3],
            'roundNumber', ARGV[4],
            'letter', ARGV[1],
            'status', ARGV[5],
            'startedAt', ARGV[6],
            'finishedAt', '')

        redis.call('RPUSH', KEYS[2], ARGV[4])
        redis.call('SADD', KEYS[3], ARGV[1])

        return 1
    ";

        var result = (int)await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
            roundKey,
            roundsKey,
            usedLettersKey
            },
            new RedisValue[]
            {
            round.Letter,
            round.RoundID,
            round.GameID,
            round.RoundNumber,
            round.Status,
            round.StartedAt.ToString("O")
            });

        if (result == -1)
            throw new InvalidOperationException("Runda već postoji!");

        if (result == -2)
            throw new InvalidOperationException("Ovo slovo je već korišćeno!");

        return round;
    }
    public async Task<GameRound?> GetByNumberAsync(int gameID, int roundNumber)
    {
        var roundKey = $"game:{gameID}:round:{roundNumber}";
        if (!await _database.KeyExistsAsync(roundKey))
        {
            return null;
        }
        var data = await _database.HashGetAllAsync(roundKey);
        return new GameRound
        {
            RoundID = (int)data.First(x => x.Name == "roundID").Value,
            GameID = (int)data.First(x => x.Name == "gameID").Value,
            RoundNumber = (int)data.First(x => x.Name == "roundNumber").Value,
            Letter = data.First(x => x.Name == "letter").Value!,
            Status = data.First(x => x.Name == "status").Value!,
            StartedAt = DateTime.Parse(data.First(x => x.Name == "startedAt").Value!),
            FinishedAt = string.IsNullOrEmpty(data.First(x => x.Name == "finishedAt").Value) ? null : DateTime.Parse(data.First(x => x.Name == "finishedAt").Value!)
        };

    }
    public async Task<bool> FinishRoundAsync(int gameID, int roundNumber)
    {
        var roundKey = $"game:{gameID}:round:{roundNumber}";

        string script = @"
        if redis.call('EXISTS', KEYS[1]) == 0 then
            return 0
        end

        local status = redis.call('HGET', KEYS[1], 'status')

        if status ~= 'Playing' then
            return 0
        end

        redis.call('HSET', KEYS[1],
            'status', 'Finished',
            'finishedAt', ARGV[1])

        return 1
    ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[] { roundKey },
            new RedisValue[]
            {
            DateTime.UtcNow.ToString("O")
            });

        return (int)result == 1;
    }
    public async Task<List<GameRound>> GetRoundsAsync(int gameID)
    {
        var roundKey = $"game:{gameID}:rounds";
        var roundNumbers = await _database.ListRangeAsync(roundKey);
        List<GameRound> rounds = new List<GameRound>();
        foreach (var number in roundNumbers)
        {
            int roundNumber = (int)number;
            var round = await GetByNumberAsync(gameID, roundNumber);
            if (round != null)
            {
                rounds.Add(round);
            }
        }
        return rounds;
    }
    public async Task<int> TryCreateNextRound(int gameID, string letter)
    {
        string script = @"
        -- Provera da li partija postoji
        if redis.call('EXISTS', KEYS[3]) == 0 then
            return -4
        end

        -- Provera statusa partije
        local gameStatus = redis.call('HGET', KEYS[3], 'status')

        if gameStatus ~= 'Playing' then
            return -5
        end

        -- Provera da li postoje prethodne runde
        local roundCount = redis.call('LLEN', KEYS[1])

        if roundCount == 0 then
            return -2
        end
        
        local previousRoundKey = ARGV[2] .. roundCount
        local previousStatus = redis.call('HGET', previousRoundKey, 'status')

        if previousStatus ~= 'Finished' then
           return -2
        end

        local previousScoredKey = previousRoundKey .. ':scored'

        if redis.call('EXISTS', previousScoredKey) == 0 then
           return -6
        end
 
        if redis.call('SISMEMBER', KEYS[2], ARGV[1]) == 1 then
           return -3
        end
        local roundNumber = roundCount + 1
        local roundKey = ARGV[2] .. roundNumber

        redis.call('HSET', roundKey,
            'roundID', roundNumber,
            'gameID', ARGV[3],
            'roundNumber', roundNumber,
            'letter', ARGV[1],
            'status', 'Playing',
            'startedAt', ARGV[4],
            'finishedAt', '')

        redis.call('RPUSH', KEYS[1], roundNumber)
        redis.call('SADD', KEYS[2], ARGV[1])

        return roundNumber
    ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
            $"game:{gameID}:rounds",
            $"game:{gameID}:usedLetters",
            $"game:{gameID}"
            },
            new RedisValue[]
            {
            letter,
            $"game:{gameID}:round:",
            gameID,
            DateTime.UtcNow.ToString("O")
            });

        return (int)result;
    }
    public async Task<int> RequestStopAsync(int gameID, int roundNumber, int userID)
    {
        string roundKey = $"game:{gameID}:round:{roundNumber}";
        string playersKey = $"game:{gameID}:players";
        string answerKey = $"game:{gameID}:round:{roundNumber}:answers";

        string script = @"
        if redis.call('EXISTS', KEYS[1]) == 0 then
            return -1
        end

        if redis.call('SISMEMBER', KEYS[2], ARGV[1]) == 0 then
            return -2
        end

        local status = redis.call('HGET', KEYS[1], 'status')

        if status ~= 'Playing' then
            return -3
        end
       
        if not redis.call('HGET', KEYS[3], ARGV[1]) then
          return -4
        end

        local currentTime = tonumber(ARGV[2])
        local stopEndsAt = currentTime + 10

        redis.call('HSET', KEYS[1],
            'status', 'Stopping',
            'stopRequestedAt', currentTime,
            'stopEndsAt', stopEndsAt,
            'stoppedBy', ARGV[1])

        return 1
    ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
            roundKey,
            playersKey,
            answerKey
            },
            new RedisValue[]
            {
            userID,
            DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            });

        return (int)result;
    }
    public async Task<long?> GetStopEndsAtAsync(
    int gameID,
    int roundNumber)
    {
        string roundKey = $"game:{gameID}:round:{roundNumber}";

        var value = await _database.HashGetAsync(
            roundKey,
            "stopEndsAt"
        );

        if (!value.HasValue)
            return null;

        return (long)value;
    }
    public async Task<bool> TryFinishRoundAsync(int gameID, int roundNumber)
    {
        string roundKey = $"game:{gameID}:round:{roundNumber}";

        string script = @"
        if redis.call('EXISTS', KEYS[1]) == 0 then
            return 0
        end

        local status = redis.call('HGET', KEYS[1], 'status')

        if status ~= 'Stopping' then
            return 0
        end

        local stopEndsAt = tonumber(
            redis.call('HGET', KEYS[1], 'stopEndsAt')
        )

        local currentTime = tonumber(ARGV[1])

        if currentTime < stopEndsAt then
            return 0
        end

        redis.call('HSET', KEYS[1],
            'status', 'Finished',
            'finishedAt', ARGV[2])

        return 1
    ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[] { roundKey },
            new RedisValue[]
            {
            DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
            DateTime.UtcNow.ToString("O")
            });

        return (int)result == 1;
    }
    public async Task<List<(int GameID, int RoundNumber)>> GetStoppingRoundsAsync()
    {
        var stoppingRounds = new List<(int GameID, int RoundNumber)>();

        var gameKeys = await _database.SetMembersAsync("games");

        foreach (var game in gameKeys)
        {
            int gameID = (int)game;

            var roundNumbers = await _database.ListRangeAsync(
                $"game:{gameID}:rounds");

            foreach (var number in roundNumbers)
            {
                int roundNumber = (int)number;

                var round = await GetByNumberAsync(gameID, roundNumber);

                if (round != null && round.Status == "Stopping")
                {
                    stoppingRounds.Add((gameID, roundNumber));
                }
            }
        }

        return stoppingRounds;
    }
}