using NapredneBazePodataka1.Models;
using NapredneBazePodataka1.Repo;

namespace NapredneBazePodataka1.Services;

public class PlayerAnswerService
{
    private readonly PlayerAnswerRepository _playerAnswerRepository;
    private readonly GameRepository _gameRepository;

    public PlayerAnswerService(PlayerAnswerRepository playerAnswerRepository, GameRepository gameRepository)
    {
        _playerAnswerRepository=playerAnswerRepository;
        _gameRepository=gameRepository;
    }
    public async Task SaveAnswersAsync(PlayerAnswers answers)
    {
        var result=await _playerAnswerRepository.SaveAsync(answers);
        if(result==-2)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        if(result==0)
        {
            throw new InvalidOperationException("Partija nije aktivna!");
        }
        if(result==-1)
        {
            throw new InvalidOperationException("Niste clan ove partije!");
        }
    }
    public async Task<List<PlayerAnswers>>GetAllAnswersAsync(int gameID)
    {
        var game=await _gameRepository.GetByIdAsync(gameID);
        if(game==null)
        {
            throw new KeyNotFoundException("Partija ne postoji!");
        }
        return await _playerAnswerRepository.GetAllByGameAsync(gameID);
    }
    public async Task StopGameAsync(int gameID, int userID)
    {
        var result=await _playerAnswerRepository.StopGameAsync(gameID, userID);
        if(result==-1)
        {
            throw new KeyNotFoundException("Igra ne postoji!");
        }
        if(result==-2)
        {
            throw new InvalidOperationException("Partija nije aktivna!");
        }
        if(result==-3)
        {
            throw new InvalidOperationException("Niste clan partije!");
        }

    }
}