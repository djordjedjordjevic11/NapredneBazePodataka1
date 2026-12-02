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
    
}