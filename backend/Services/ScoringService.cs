using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class ScoringService
{
    private readonly PlayerAnswerRepository _playerAnswerRepository;
    private readonly CategoryRepository _categoryRepository;
    private readonly ScoringRepository _scoringRepository;
    private readonly GameRoundRepository _gameRoundRepository;
    private readonly GameRepository _gameRepository;
    public ScoringService(PlayerAnswerRepository playerAnswerRepository, CategoryRepository categoryRepository, ScoringRepository scoringRepository, GameRoundRepository gameRoundRepository, GameRepository gameRepository)
    {
        _playerAnswerRepository = playerAnswerRepository;
        _categoryRepository = categoryRepository;
        _scoringRepository = scoringRepository;
        _gameRoundRepository = gameRoundRepository;
        _gameRepository = gameRepository;
    }
    private int CalculatePoints(bool isValid, int sameAnswers)
    {
        if (!isValid)
        {
            return 0;
        }
        if (sameAnswers > 1)
        {
            return 5;
        }
        return 10;
    }
    private async Task<bool> IsAnswerValidAsync(string category, string answer, string letter)
    {
        if (string.IsNullOrWhiteSpace(answer))
        {
            return false;
        }

        if (!answer.Trim().StartsWith(letter, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return await _categoryRepository.IsValidWordAsync(category, answer);
    }
    private async Task<int> CalculateCategoryScoreAsync(string category, string answer, string letter, int sameAnswers)
    {
        bool isValid = await IsAnswerValidAsync(category, answer, letter);
        return CalculatePoints(isValid, sameAnswers);
    }

    private string GetCategoryAnswer(PlayerAnswers player, string category)
    {
        if (category == "drzava")
        {
            return player.Country;
        }
        if (category == "grad")
        {
            return player.City;
        }
        if (category == "reka")
        {
            return player.River;
        }
        if (category == "zivotinja")
        {
            return player.Animal;
        }
        if (category == "planina")
        {
            return player.Mountain;
        }
        return string.Empty;
    }
    private int CountSameAnswers(List<PlayerAnswers> answers, string answer, string category)
    {
        int count = 0;

        foreach (var player in answers)
        {
            string playerAnswer = GetCategoryAnswer(player, category);

            if (!string.IsNullOrWhiteSpace(playerAnswer) &&
                playerAnswer.Trim().Equals(
                    answer.Trim(),
                    StringComparison.OrdinalIgnoreCase))
            {
                count++;
            }
        }

        return count;
    }
    public async Task<bool> ScoreRoundAsync(int gameID, int roundNumber)
    {
        var round = await _gameRoundRepository.GetByNumberAsync(
            gameID, roundNumber);

        if (round == null || round.Status != "Finished")
        {
            return false;
        }

        var answers = await _playerAnswerRepository.GetAllByRoundAsync(
            gameID, round.RoundID);

        var playersIDs = await _gameRepository.GetPlayersIdsAsync(gameID);

        Dictionary<int, int> scores = new Dictionary<int, int>();

        foreach (var playerID in playersIDs)
        {
            int userID = (int)playerID;

            var playerAnswers = answers.FirstOrDefault(
                x => x.UserID == userID);

            if (playerAnswers == null)
            {
                scores[userID] = 0;
                continue;
            }

            int points = 0;

            points += await CalculateCategoryScoreAsync(
                "drzava", playerAnswers.Country, round.Letter,
                CountSameAnswers(answers, playerAnswers.Country, "drzava"));

            points += await CalculateCategoryScoreAsync(
                "grad", playerAnswers.City, round.Letter,
                CountSameAnswers(answers, playerAnswers.City, "grad"));

            points += await CalculateCategoryScoreAsync(
                "reka", playerAnswers.River, round.Letter,
                CountSameAnswers(answers, playerAnswers.River, "reka"));

            points += await CalculateCategoryScoreAsync(
                "zivotinja", playerAnswers.Animal, round.Letter,
                CountSameAnswers(answers, playerAnswers.Animal, "zivotinja"));

            points += await CalculateCategoryScoreAsync(
                "planina", playerAnswers.Mountain, round.Letter,
                CountSameAnswers(answers, playerAnswers.Mountain, "planina"));

            scores[userID] = points;
        }
        return await _scoringRepository.SaveRoundScoresAsync(gameID,round.RoundID,scores);
    }
}
