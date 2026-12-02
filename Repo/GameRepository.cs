using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;
using StackExchange.Redis;
public class GameRepository
{
    private readonly IDatabase _database;
    public GameRepository(IConnectionMultiplexer redis)
    {
        _database=redis.GetDatabase();
    }
    public async Task<Game>CreateAsync(Game game)
    {
        var id=(int)await _database.StringIncrementAsync("game:id:seq");
        game.ID=id;
        game.CreateAt=DateTime.UtcNow;
        game.Status="Waiting";

        HashEntry[] entries = [
            new("id", game.ID),
            new("creatorID", game.CreatorID),
            new("name", game.Name),
            new("status", game.Status),
            new("createdAt", new DateTimeOffset(game.CreateAt).ToUnixTimeSeconds())
        ];
        await _database.HashSetAsync($"game:{id}", entries);
        return game;
    }
}