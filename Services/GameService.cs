using NapredneBazePodataka1.Models;

namespace NapredneBazePodataka1.Services;

public class GameService
{
    private readonly GameRepository _gameRepository;
    public GameService(GameRepository gameRepository)
    {
        _gameRepository=gameRepository;
    }
    public async Task<Game> CreateGameAsync(int userId, string name)
    {
        if(string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Morate uneti naziv partije");
        }
        var game=new Game
        {
            CreatorID=userId,
            Name=name.Trim(),
            Status="Waiting"
        };
        var createdGame= await _gameRepository.CreateAsync(game);
        await _gameRepository.AddPlayerAsync(createdGame.ID, userId);

        return createdGame;
    }
    public async Task JoinGameAsync(int gameId, int userId)
    {
        var result=await _gameRepository.JoinGameAsync(gameId, userId);
        if(result==-1)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        if(result==-2)
        {
            throw new InvalidOperationException("Partija jos nije otvorena!");
        }
        if(result==0)
        {
            throw new InvalidOperationException("Vec ste prikljuceni ovoj partiji!");
        }
        if(result==-3)
        {
            throw new InvalidOperationException("Partija je puna!");
        }

    }
    
}