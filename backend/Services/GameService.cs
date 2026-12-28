
using NapredneBazePodataka1.Models;
using System.Linq;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class GameService
{
    private readonly GameRepository _gameRepository;
    private readonly UserRepository _userRepository;
    private readonly ScoringRepository _scoringRepository;

    public GameService(
        GameRepository gameRepository,
        UserRepository userRepository,
        ScoringRepository scoringRepository)
    {
        _gameRepository = gameRepository;
        _userRepository = userRepository;
        _scoringRepository = scoringRepository;
    }

    public async Task<bool> IsPlayerInGameAsync(int gameID, int userID)
    {
        return await _gameRepository.IsPlayerInGameAsync(gameID, userID);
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
            throw new KeyNotFoundException("Partija ne postoji!");

        if (result == -2)
            throw new InvalidOperationException("Partija je pocela!");

        if (result == 0)
            throw new InvalidOperationException("Vec ste prikljuceni ovoj partiji!");

        if (result == -3)
            throw new InvalidOperationException("Partija je puna!");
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
                continue;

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
                var user = await _userRepository.GetByIdAsync(userID);

                return new StartGameResponseDTO
                {
                    Letter = letter.ToString(),
                    StartedByUserName = user!.UserName
                };
            }

            if (result == -6)
                throw new InvalidOperationException("Prva runda vec postoji!");
        }

        throw new InvalidOperationException("Sva slova su vec iskoriscena!");
    }

    public async Task<List<GameLobbyDTO>> GetAvailableGamesAsync()
    {
        var gamesIds = await _gameRepository.GetAllGamesIdsAsync();

        List<GameLobbyDTO> games = new List<GameLobbyDTO>();

        foreach (var id in gamesIds)
        {
            int gameID = (int)id;

            var game = await _gameRepository.GetByIdAsync(gameID);

            if (game == null || game.Status != "Waiting")
                continue;

            var playersCount = await _gameRepository.GetPlayersCountAsync(gameID);

            games.Add(new GameLobbyDTO
            {
                ID = game.ID,
                Name = game.Name,
                CreatorID = game.CreatorID,
                Status = game.Status,
                PlayersCount = playersCount
            });
        }

        return games;
    }

    public async Task<GameRoomDTO> GetGameRoomAsync(int gameID)
    {
        var game = await _gameRepository.GetByIdAsync(gameID);

        if (game == null)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }

        // Uzimamo stvarne bodove iz Redis Sorted Set-a.
        var scores = await _scoringRepository.GetScoreAsync(gameID);

        var playersIDs = await _gameRepository.GetPlayersIdsAsync(gameID);

        List<GameRoomPlayerDTO> players = new List<GameRoomPlayerDTO>();

        foreach (var playerID in playersIDs)
        {
            int userID = (int)playerID;

            var user = await _userRepository.GetByIdAsync(userID);

            if (user == null)
                continue;

            // Ako igrač još nema bodove, njegov rezultat je 0.
            scores.TryGetValue(userID, out int points);

            players.Add(new GameRoomPlayerDTO
            {
                UserID = user.ID,
                UserName = user.UserName,
                Name = user.Name,
                LastName = user.LastName,
                IsCreator = user.ID == game.CreatorID,
                Points = points
            });
        }

        players = players
            .OrderByDescending(p => p.Points)
            .ThenBy(p => p.UserName)
            .ToList();

        return new GameRoomDTO
        {
            GameID = game.ID,
            Name = game.Name,
            Status = game.Status,
            PlayersCount = players.Count,
            Players = players
        };
    }
}
