using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;
using System.Text.Json;

namespace NapredneBazePodataka1.Services;

public class PlayerAnswerService
{
    private readonly PlayerAnswerRepository _playerAnswerRepository;
    private readonly GameRepository _gameRepository;
    private readonly CategoryRepository _categoryRepository;
    public PlayerAnswerService(PlayerAnswerRepository playerAnswerRepository, GameRepository gameRepository, CategoryRepository categoryRepository)
    {
        _playerAnswerRepository = playerAnswerRepository;
        _gameRepository = gameRepository;
        _categoryRepository = categoryRepository;
    }
    public async Task SaveAnswersAsync(PlayerAnswers answers)
    {
        var result = await _playerAnswerRepository.SaveAsync(answers);
        if (result == -2)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        if (result == 0)
        {
            throw new InvalidOperationException("Partija nije aktivna!");
        }
        if (result == -1)
        {
            throw new InvalidOperationException("Niste clan ove partije!");
        }
    }
    public async Task<List<PlayerAnswers>> GetAllAnswersAsync(int gameID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);
        if (game == null)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        return await _playerAnswerRepository.GetAllByGameAsync(gameID);
    }
    public async Task StopGameAsync(int gameID, int userID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);

        if (game == null)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }

        if (game.Status != "Playing")
        {
            throw new InvalidOperationException("Partija nije aktivna!");
        }

        bool isPlayer = await _gameRepository.IsPlayerInGameAsync(
            gameID, userID);

        if (!isPlayer)
        {
            throw new InvalidOperationException("Niste clan partije!");
        }

        var answerJson = await _playerAnswerRepository.GetAnswerJsonAsync(
            gameID, userID);

        if (string.IsNullOrEmpty(answerJson))
        {
            throw new InvalidOperationException(
                "Morate popuniti sva polja!");
        }

        var answers = JsonSerializer.Deserialize<PlayerAnswers>(answerJson);

        if (answers == null ||
            answers.GameID != gameID ||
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

        var result = await _playerAnswerRepository.StopGameAsync(
            gameID, userID, answerJson);

        if (result == -1)
            throw new KeyNotFoundException("Partija ne postoji!");

        if (result == -2)
            throw new InvalidOperationException("Partija nije aktivna!");

        if (result == -3)
            throw new InvalidOperationException("Niste clan partije!");

        if (result == -4)
            throw new InvalidOperationException("Odgovori nisu sacuvani!");

        if (result == -5)
            throw new InvalidOperationException(
                "Odgovori su promenjeni. Pokusajte ponovo!");
    }
}