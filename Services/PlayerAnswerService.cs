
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

    public async Task StopRoundAsync(
        int gameID, int roundID, int userID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);

        if (game == null)
            throw new KeyNotFoundException("Partija ne postoji!");

        if (game.Status != "Playing")
            throw new InvalidOperationException("Partija nije aktivna!");

        bool isPlayer = await _gameRepository.IsPlayerInGameAsync(
            gameID, userID);

        if (!isPlayer)
            throw new InvalidOperationException("Niste clan partije!");

        var round = await _gameRoundRepository.GetByNumberAsync(
            gameID, roundID);

        if (round == null)
            throw new KeyNotFoundException("Runda ne postoji!");

        if (round.Status != "Playing")
            throw new InvalidOperationException("Runda nije aktivna!");

        var answerJson = await _playerAnswerRepository.GetAnswerJsonAsync(
            gameID, roundID, userID);

        if (string.IsNullOrEmpty(answerJson))
            throw new InvalidOperationException(
                "Morate popuniti sva polja!");

        var answers = JsonSerializer.Deserialize<PlayerAnswers>(answerJson);

        if (answers == null ||
            answers.GameID != gameID ||
            answers.RoundID != roundID ||
            answers.UserID != userID)
        {
            throw new InvalidOperationException("Neispravni odgovori!");
        }

        if (string.IsNullOrWhiteSpace(answers.Country) ||
            string.IsNullOrWhiteSpace(answers.City) ||
            string.IsNullOrWhiteSpace(answers.Animal) ||
            string.IsNullOrWhiteSpace(answers.River) ||
            string.IsNullOrWhiteSpace(answers.Mountain))
        {
            throw new InvalidOperationException(
                "Morate popuniti svih pet polja!");
        }

        string letter = round.Letter.Trim();

        if (!answers.Country.Trim().StartsWith(
                letter, StringComparison.OrdinalIgnoreCase) ||
            !answers.City.Trim().StartsWith(
                letter, StringComparison.OrdinalIgnoreCase) ||
            !answers.Animal.Trim().StartsWith(
                letter, StringComparison.OrdinalIgnoreCase) ||
            !answers.River.Trim().StartsWith(
                letter, StringComparison.OrdinalIgnoreCase) ||
            !answers.Mountain.Trim().StartsWith(
                letter, StringComparison.OrdinalIgnoreCase))
        {
            throw new InvalidOperationException(
                "Svi odgovori moraju pocinjati zadatim slovom!");
        }

        bool countryValid = await _categoryRepository.IsValidWordAsync(
            "drzava", answers.Country);

        bool cityValid = await _categoryRepository.IsValidWordAsync(
            "grad", answers.City);

        bool animalValid = await _categoryRepository.IsValidWordAsync(
            "zivotinja", answers.Animal);

        bool riverValid = await _categoryRepository.IsValidWordAsync(
            "reka", answers.River);

        bool mountainValid = await _categoryRepository.IsValidWordAsync(
            "planina", answers.Mountain);

        if (!countryValid || !cityValid || !animalValid ||
            !riverValid || !mountainValid)
        {
            throw new InvalidOperationException(
                "Svi odgovori moraju biti tacni da biste zaustavili rundu!");
        }

        var result = await _playerAnswerRepository.StopRoundAsync(
            gameID, roundID, userID, answerJson);

        if (result == -1)
            throw new KeyNotFoundException("Partija ne postoji!");

        if (result == -2)
            throw new InvalidOperationException("Partija nije aktivna!");

        if (result == -3)
            throw new KeyNotFoundException("Runda ne postoji!");

        if (result == -4)
            throw new InvalidOperationException("Runda nije aktivna!");

        if (result == -5)
            throw new InvalidOperationException("Niste clan partije!");

        if (result == -6)
            throw new InvalidOperationException("Odgovori nisu sacuvani!");

        if (result == -7)
            throw new InvalidOperationException(
                "Odgovori su promenjeni. Pokusajte ponovo!");
    }
}
