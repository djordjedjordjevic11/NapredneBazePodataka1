namespace NapredneBazePodataka1.Repo;

using NapredneBazePodataka1.Models;
using StackExchange.Redis;
public class GameRepository
{
    private readonly IDatabase _database;
    public GameRepository(IConnectionMultiplexer redis)
    {
        _database = redis.GetDatabase();
    }
    public async Task<Game> CreateAsync(Game game)
    {
        var id = (int)await _database.StringIncrementAsync("game:id:seq");
        game.ID = id;
        game.CreatedAt = DateTime.UtcNow;
        game.Status = "Waiting";

        HashEntry[] entries = [
            new("id", game.ID),
            new("creatorID", game.CreatorID),
            new("name", game.Name),
            new("status", game.Status),
            new("createdAt", new DateTimeOffset(game.CreatedAt).ToUnixTimeSeconds())
        ];
        await _database.HashSetAsync($"game:{id}", entries);
        await _database.SetAddAsync("games", id);
        return game;
    }
    public async Task AddPlayerAsync(int gameID, int userID)
    {
        await _database.SetAddAsync($"game:{gameID}:players", userID);
    }
    public async Task<long> GetPlayersCountAsync(int gameId)
    {
        return await _database.SetLengthAsync($"game:{gameId}:players");
    }
    public async Task<RedisValue[]> GetAllGamesIdsAsync()
    {
        return await _database.SetMembersAsync("games");
    }

    public async Task<Game?> GetByIdAsync(int gameID)
    {
        var entries = await _database.HashGetAllAsync($"game:{gameID}");
        if (entries.Length == 0)
        {
            return null;
        }
        var game = new Game
        {
            ID = (int)entries.First(x => x.Name == "id").Value,
            CreatorID = (int)entries.First(x => x.Name == "creatorID").Value,
            Name = entries.First(x => x.Name == "name").Value!,
            Status = entries.First(x => x.Name == "status").Value!,
            CreatedAt = DateTimeOffset.FromUnixTimeSeconds(
            (long)entries.First(x => x.Name == "createdAt").Value).UtcDateTime
        };
        return game;

    }
    public async Task<int> JoinGameAsync(int gameId, int userId)
    {
        string script = @"
        if redis.call('EXISTS', KEYS[1])==0 then
        return -1
        end

        if redis.call('HGET', KEYS[1], 'status')~='Waiting' then
        return -2
        end

        if redis.call('SISMEMBER', KEYS[2], ARGV[1])==1 then
        return 0
        end

        if redis.call('SCARD', KEYS[2])>=5 then
        return -3
        end

        redis.call('SADD', KEYS[2], ARGV[1]) 
        return 1
        ";
        var result = await _database.ScriptEvaluateAsync(script, new RedisKey[]
        {
            $"game:{gameId}",
            $"game:{gameId}:players"
        },
        new RedisValue[]
        {
            userId
        });

        return (int)result;
    }

    public async Task<int> StartGameAsync(int gameID, int userID, string letter)
    {
        string script = @"
        -- Provera postojanja partije
        if redis.call('EXISTS', KEYS[1]) == 0 then
            return -1
        end

        -- Provera statusa partije
        if redis.call('HGET', KEYS[1], 'status') ~= 'Waiting' then
            return -2
        end

        -- Provera broja igraca
        if redis.call('SCARD', KEYS[2]) < 2 then
            return -3
        end

        -- Provera clanstva
        if redis.call('SISMEMBER', KEYS[2], ARGV[1]) == 0 then
            return -4
        end

        -- Provera koriscenog slova
        if redis.call('SISMEMBER', KEYS[3], ARGV[2]) == 1 then
            return -5
        end

        -- Provera da prva runda vec ne postoji
        if redis.call('EXISTS', KEYS[5]) == 1 then
            return -6
        end

        -- Kreiranje prve runde
        redis.call('HSET', KEYS[5],
            'roundID', 1,
            'gameID', ARGV[3],
            'roundNumber', 1,
            'letter', ARGV[2],
            'status', 'Playing',
            'startedAt', ARGV[4],
            'finishedAt', '')

        -- Dodavanje prve runde u listu
        redis.call('RPUSH', KEYS[4], 1)

        -- Evidentiranje iskoriscenog slova
        redis.call('SADD', KEYS[3], ARGV[2])

        -- Pokretanje partije
        redis.call('HSET', KEYS[1],
            'status', 'Playing',
            'letter', ARGV[2],
            'startedBy', ARGV[1])

        return 1
    ";

        var result = await _database.ScriptEvaluateAsync(
            script,
            new RedisKey[]
            {
            $"game:{gameID}",
            $"game:{gameID}:players",
            $"game:{gameID}:usedLetters",
            $"game:{gameID}:rounds",
            $"game:{gameID}:round:1"
            },
            new RedisValue[]
            {
            userID,
            letter,
            gameID,
            DateTime.UtcNow.ToString("O")
            });

        return (int)result;
    }

    public async Task<bool> IsPlayerInGameAsync(int gameID, int userID)
    {
        return await _database.SetContainsAsync($"game:{gameID}:players", userID);
    }
    public async Task NextRoundAsync(int gameID, string letter)
    {
        await _database.KeyDeleteAsync($"game:{gameID}:answers");
        await _database.SetAddAsync($"game:{gameID}:letters", letter);
        await _database.HashSetAsync($"game:{gameID}", new HashEntry[]
        {
            new("status", "Playing"),
            new("letter", letter)
        });
    }
    public async Task FinishAsync(int gameID)
    {
        await _database.HashSetAsync($"game:{gameID}", "status", "Finished");
    }
    public async Task<RedisValue[]> GetPlayersIdsAsync(int gameID)
    {
        return await _database.SetMembersAsync($"game:{gameID}:players");
    }
    public async Task<bool> HasWinnerAsync(int gameID)
    {
        string key = $"game:{gameID}:scores";

        var entries = await _database.SortedSetRangeByRankWithScoresAsync(
            key,
            0,
            0,
            Order.Descending
        );

        if (entries.Length == 0)
            return false;

        return entries[0].Score >= 100;
    }

}