
using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;
using System.Text.Json;

namespace NapredneBazePodataka1.Services;

public class PlayerAnswerService
{
    private readonly PlayerAnswerRepository _playerAnswerRepository;
    private readonly GameRepository _gameRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly GameRoundRepository _gameRoundRepository;

    public PlayerAnswerService(
        PlayerAnswerRepository playerAnswerRepository,
        GameRepository gameRepository,
        CategoryRepository categoryRepository,
        GameRoundRepository gameRoundRepository)
    {
        _playerAnswerRepository = playerAnswerRepository;
        _gameRepository = gameRepository;
        _categoryRepository = categoryRepository;
        _gameRoundRepository = gameRoundRepository;
    }

    public async Task SaveAnswersAsync(PlayerAnswers answers)
    {
        var result = await _playerAnswerRepository.SaveAsync(answers);

        if (result == -2)
            throw new KeyNotFoundException("Partija ne postoji!");

        if (result == 0)
            throw new InvalidOperationException("Partija nije aktivna!");

        if (result == -1)
            throw new InvalidOperationException("Niste clan ove partije!");

        if (result == -3)
            throw new KeyNotFoundException("Runda ne postoji!");

        if (result == -4)
            throw new InvalidOperationException("Runda nije aktivna!");
    }

    public async Task<List<PlayerAnswers>> GetAllAnswersAsync(
        int gameID, int roundID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);

        if (game == null)
            throw new KeyNotFoundException("Partija ne postoji!");

        var round = await _gameRoundRepository.GetByNumberAsync(
            gameID, roundID);

        if (round == null)
            throw new KeyNotFoundException("Runda ne postoji!");

        return await _playerAnswerRepository.GetAllByRoundAsync(
            gameID, roundID);
    }
    public async Task RequestStopAsync(
    int gameID, int roundID, int userID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);

        if (game == null)
            throw new KeyNotFoundException("Partija ne postoji!");

        if (game.Status != "Playing")
            throw new InvalidOperationException("Partija nije aktivna!");

        var round = await _gameRoundRepository.GetByNumberAsync(
            gameID, roundID);

        if (round == null)
            throw new KeyNotFoundException("Runda ne postoji!");

        if (round.Status != "Playing")
            throw new InvalidOperationException("Runda nije aktivna!");

        var answerJson = await _playerAnswerRepository.GetAnswerJsonAsync(
            gameID, roundID, userID);

        if (answerJson == null)
            throw new InvalidOperationException(
                "Morate prvo predati odgovore!");

        var answers = JsonSerializer.Deserialize<PlayerAnswers>(
            answerJson);

        if (answers == null)
            throw new InvalidOperationException(
                "Greška prilikom čitanja odgovora!");

        bool valid = await ValidateStopAnswersAsync(
            answers, round.Letter);

        if (!valid)
            throw new InvalidOperationException(
                "Ne možete aktivirati STOP! Svi odgovori moraju biti tačni.");

        var result = await _gameRoundRepository.RequestStopAsync(
            gameID, roundID, userID);

        if (result == -1)
            throw new KeyNotFoundException("Runda ne postoji!");

        if (result == -2)
            throw new InvalidOperationException("Niste član partije!");

        if (result == -3)
            throw new InvalidOperationException("Runda nije aktivna!");
    }
    public async Task<long?> GetStopEndsAtAsync(
    int gameID,
    int roundNumber)
    {
        return await _gameRoundRepository.GetStopEndsAtAsync(
            gameID,
            roundNumber
        );
    }
    private async Task<bool> ValidateStopAnswersAsync(
    PlayerAnswers answers, string letter)
    {
        if (string.IsNullOrWhiteSpace(answers.Country) ||
            string.IsNullOrWhiteSpace(answers.City) ||
            string.IsNullOrWhiteSpace(answers.River) ||
            string.IsNullOrWhiteSpace(answers.Animal) ||
            string.IsNullOrWhiteSpace(answers.Mountain))
        {
            return false;
        }

        var checks = new[]
        {
        ("drzava", answers.Country),
        ("grad", answers.City),
        ("reka", answers.River),
        ("zivotinja", answers.Animal),
        ("planina", answers.Mountain)
    };

        foreach (var check in checks)
        {
            string answer = check.Item2.Trim();

            if (!answer.StartsWith(
                letter, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            bool valid = await _categoryRepository.IsValidWordAsync(
                check.Item1, answer);

            if (!valid)
                return false;
        }

        return true;
    }
}
