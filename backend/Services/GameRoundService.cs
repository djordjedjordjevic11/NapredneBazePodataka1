using System.Formats.Asn1;
using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class GameRoundService
{
    private GameRoundRepository _gameRoundRepository;
    private readonly GameRepository _gameRepository;
    public GameRoundService(GameRoundRepository gameRoundRepository, GameRepository gameRepository)
    {
        _gameRoundRepository = gameRoundRepository;
        _gameRepository = gameRepository;
    }
    public async Task<GameRound> CreateRoundAsync(GameRound round)
    {
        return await _gameRoundRepository.CreateRoundAsync(round);
    }

    public async Task<GameRound?> GetByNumberAsync(int gameID, int roundNumber)
    {
        return await _gameRoundRepository.GetByNumberAsync(gameID, roundNumber);
    }
    public async Task<bool> FinishRoundAsync(int gameID, int roundNumber)
    {
        return await _gameRoundRepository.FinishRoundAsync(gameID, roundNumber);
    }
    public async Task<List<GameRound>> GetRoundsAsync(int gameID)
    {
        return await _gameRoundRepository.GetRoundsAsync(gameID);
    }

    public async Task<GameRound> CreateNextRoundAsync(int gameID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);

        if (game == null)
            throw new KeyNotFoundException("Partija ne postoji!");

        if (game.Status == "Finished")
            throw new InvalidOperationException("Igra je završena!");

        string letters = "ABCDEFGHIJKLMNOPRSTUVZ";

        List<char> availableLetters = letters.ToList();

        Random random = new Random();

        while (availableLetters.Count > 0)
        {
            int index = random.Next(availableLetters.Count);
            char letter = availableLetters[index];

            availableLetters.RemoveAt(index);

            int result = await _gameRoundRepository.TryCreateNextRound(
                gameID, letter.ToString());

            if (result == -3)
                continue;

            if (result == -2)
                throw new InvalidOperationException("Prethodna runda nije zavrsena!");

            if (result == -4)
            {
                throw new KeyNotFoundException("Parija ne postoji!");
            }
            if (result == -5)
            {
                throw new InvalidOperationException("Parija nije aktivna!");
            }
            if (result == -6)
            {
                throw new InvalidOperationException("Prethodna runda jos nije bodovana!");
            }
            if (result > 0)
            {
                return new GameRound
                {
                    RoundID = result,
                    GameID = gameID,
                    RoundNumber = result,
                    Letter = letter.ToString(),
                    Status = "Playing",
                    StartedAt = DateTime.UtcNow
                };
            }
        }

        throw new InvalidOperationException("Sva slova su vec iskoriscena!");
    }
    public async Task<int> RequestStopAsync(int gameID, int roundNumber, int userID)
    {
        return await _gameRoundRepository.RequestStopAsync(gameID, roundNumber, userID);
    }
    public async Task<bool> TryFinishRoundAsync(int gameID, int roundNumber)
    {
        return await _gameRoundRepository.TryFinishRoundAsync(gameID, roundNumber);
    }
}