using NapredneBazePodataka1.Models;
using StackExchange.Redis;

namespace NapredneBazePodataka1.Repo;

public class UserRepository
{
    private readonly IDatabase _database;
    public UserRepository(IConnectionMultiplexer redis)
    {
        _database=redis.GetDatabase();
    }
    public async Task<User?>CreateAsync(User user)
    {
        var usernameKey=$"user:username:{user.UserName.ToLowerInvariant()}";
        var existingId=await _database.StringGetAsync(usernameKey);
        if(existingId.HasValue)
        {
            return null;
        }

        var id=(int)await _database.StringIncrementAsync("user:id:seq");
        var reserved=await _database.StringSetAsync(usernameKey, id, when:When.NotExists);

        if(!reserved)
        {
          return null;
        }
        
        user.ID=id;
        if(user.CreatedAt==default)
        user.CreatedAt=DateTime.UtcNow;

        HashEntry[] hashEntries=
        [
            new("id", user.ID),
            new("name", user.Name),
            new("lastName", user.LastName),
            new("userName", user.UserName),
            new("passwordHash", user.PasswordHash),
            new("totalPoints", user.TotalPoints),
            new("gamesPlayed", user.GamesPlayed),
            new("createdAt", new DateTimeOffset(user.CreatedAt).ToUnixTimeSeconds())
        ];

        await _database.HashSetAsync($"user:{id}", hashEntries);

        await _database.SortedSetAddAsync(
            "users:all",
            id,
            new DateTimeOffset(user.CreatedAt).ToUnixTimeSeconds()
        );

        return user;
    }
    public async Task<User?>GetByIdAsync(int id)
    {
        var enteries=await _database.HashGetAllAsync($"user:{id}");
        if(enteries.Length==0) return null;

        var data=enteries.ToDictionary(e=>e.Name.ToString(), e=>e.Value);

        return new User
        {
            ID=id, 
            Name=data["name"]!,
            LastName=data["lastName"]!,
            UserName=data["userName"]!,
            PasswordHash=data["passwordHash"]!,
            TotalPoints=(int)data.GetValueOrDefault("totalPoints"),
            GamesPlayed=(int)data.GetValueOrDefault("gamesPlayed"),
            CreatedAt=DateTimeOffset.FromUnixTimeSeconds((long)data.GetValueOrDefault("createdAt")).UtcDateTime
        };
    }
    public async Task<User?> GetByUserNameAsync(string UserName)
    {
        var value=await _database.StringGetAsync($"user:username:{UserName.ToLowerInvariant()}");
        if(value.IsNullOrEmpty)
        {
            return null;
        }
        else
        {
           return await GetByIdAsync((int)value);
        }
    }
}