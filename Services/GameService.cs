using NapredneBazePodataka1.Models;
using System.Linq;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class GameService
{
    private readonly GameRepository _gameRepository;
    private readonly UserRepository _userRepository;
    private readonly GameRoundService _gameRoundService;
    public GameService(GameRepository gameRepository, UserRepository userRepository, GameRoundService gameRoundService)
    {
        _gameRepository = gameRepository;
        _userRepository = userRepository;
        _gameRoundService=gameRoundService;
    }
    public async Task<Game> CreateGameAsync(int userId, string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("Morate uneti naziv partije");
        }
        var game = new Game
        {
            CreatorID = userId,
            Name = name.Trim(),
            Status = "Waiting"
        };
        var createdGame = await _gameRepository.CreateAsync(game);
        await _gameRepository.AddPlayerAsync(createdGame.ID, userId);

        return createdGame;
    }
    public async Task JoinGameAsync(int gameId, int userId)
    {
        var result = await _gameRepository.JoinGameAsync(gameId, userId);
        if (result == -1)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        if (result == -2)
        {
            throw new InvalidOperationException("Partija je pocela!");
        }
        if (result == 0)
        {
            throw new InvalidOperationException("Vec ste prikljuceni ovoj partiji!");
        }
        if (result == -3)
        {
            throw new InvalidOperationException("Partija je puna!");
        }

    }

    public async Task<StartGameResponseDTO> StartGameAsync(int gameID, int userID)
    {
        string letters = "ABCDEFGHIJKLMNOPRSTUVZ";
        List<char> availableLetters = letters.ToList();

        Random random = new Random();

        while (availableLetters.Count > 0)
        {
            int index = random.Next(availableLetters.Count);
            char letter = availableLetters[index];

            availableLetters.RemoveAt(index);

            var result = await _gameRepository.StartGameAsync(
                gameID, userID, letter.ToString());

            if (result == -5)
            {
                continue;
            }

            if (result == -1)
                throw new KeyNotFoundException("Partija ne postoji!");

            if (result == -2)
                throw new InvalidOperationException("Partija je vec pokrenuta!");

            if (result == -3)
                throw new InvalidOperationException("Nema dovoljno igraca!");

            if (result == -4)
                throw new InvalidOperationException("Niste clan ove partije!");

            if (result == 1)
            {
                var round=new GameRound
                {
                    RoundID=1,
                    GameID=gameID,
                    RoundNumber=1,
                    Letter=letter.ToString(),
                    Status="Playing",
                    StartedAt=DateTime.UtcNow
                };
                await _gameRoundService.CreateRoundAsync(round);
                
                var user = await _userRepository.GetByIdAsync(userID);

                return new StartGameResponseDTO
                {
                    Letter = letter.ToString(),
                    StartedByUserName = user!.UserName
                };
            }
        }

        throw new InvalidOperationException("Sva slova su vec iskoriscena!");
    }
}