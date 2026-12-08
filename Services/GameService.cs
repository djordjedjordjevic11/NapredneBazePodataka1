using NapredneBazePodataka1.Models;
using System.Linq;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class GameService
{
    private readonly GameRepository _gameRepository;
    private readonly AuthService _authService;
    private readonly UserRepository _userRepository;
    public GameService(GameRepository gameRepository, AuthService authService, UserRepository userRepository)
    {
        _gameRepository=gameRepository;
        _authService=authService;
        _userRepository=userRepository;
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
    public async Task<StartGameResponseDTO> StartGameAsync(int gameID, int userID)
    {
        string letters="ABCDEFGHIJKLMNOPRSTUVZ";
        Random random=new Random();
        char letter=letters[random.Next(letters.Length)];

        var result=await _gameRepository.StartGameAsync(gameID, userID, letter.ToString());
        if(result==-1)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        if(result==-2)
        {
            throw new InvalidOperationException("Partija je vec pokrenuta");
        }
        if(result==-3)
        {
            throw new InvalidOperationException("Nema dovoljno igraca!");
        }

        var user=await _userRepository.GetByIdAsync(userID);
        return new StartGameResponseDTO
        {
            Letter=letter.ToString(),
            StartedByUserName=user!.UserName
        };
    }
    
}