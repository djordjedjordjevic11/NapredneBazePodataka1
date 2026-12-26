using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameRoundController : ControllerBase
{
    private readonly GameRoundService _gameRoundService;
    private readonly AuthService _authService;
    private readonly GameService _gameService;
    private readonly ScoringService _scoringService;
    private readonly PlayerAnswerService _playerAnswerService;
    public GameRoundController(GameRoundService gameRoundService, AuthService authService, GameService gameService, ScoringService scoringService, PlayerAnswerService playerAnswerService)
    {
        _gameRoundService = gameRoundService;
        _authService = authService;
        _gameService = gameService;
        _scoringService=scoringService;
        _playerAnswerService=playerAnswerService;
    }
    [HttpGet("GetRounds/{gameID}")]
    public async Task<IActionResult> GetRounds([FromHeader(Name = "X-Token")] string? token, int gameID)
    {
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }
        var user = await _authService.GetUserByTokenAsync(token);
        if (user == null)
        {
            return Unauthorized();
        }
        bool isPlayer = await _gameService.IsPlayerInGameAsync(gameID, user.ID);
        if (!isPlayer)
        {
            return BadRequest("Niste clan partije!");
        }
        try
        {
            var rounds = await _gameRoundService.GetRoundsAsync(gameID);
            return Ok(rounds);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("GetRoundByNumber/{gameID}/{roundNumber}")]
    public async Task<IActionResult> GetRoundByNumber([FromHeader(Name = "X-Token")] string? token, int gameID, int roundNumber)
    {
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }
        var user = await _authService.GetUserByTokenAsync(token);
        if (user == null)
        {
            return Unauthorized();
        }

        bool isPlayer = await _gameService.IsPlayerInGameAsync(gameID, user.ID);
        if (!isPlayer)
        {
            return BadRequest("Niste clan partije!");
        }

        try
        {
            var round = await _gameRoundService.GetByNumberAsync(gameID, roundNumber);
            if (round == null)
            {
                return NotFound("Runda ne postoji!");
            }
            return Ok(round);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("CreateNextRound/{gameID}")]
    public async Task<IActionResult> CreateNextRound([FromHeader(Name = "X-Token")] string? token, int gameID)
    {
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }
        var user = await _authService.GetUserByTokenAsync(token);
        if (user == null)
        {
            return Unauthorized();
        }

        bool isPlayer = await _gameService.IsPlayerInGameAsync(gameID, user.ID);
        if (!isPlayer)
        {
            return BadRequest("Niste clan partije!");
        }

        try
        {
            var round = await _gameRoundService.CreateNextRoundAsync(gameID);
            return Ok(round);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("RequestStop/{gameID}/{roundNumber}")]
    public async Task<IActionResult> RequestStop(
    [FromHeader(Name = "X-Token")] string? token,
    int gameID,
    int roundNumber)
    {
        if (string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }

        var user = await _authService.GetUserByTokenAsync(token);

        if (user == null)
        {
            return Unauthorized();
        }

        try
        {
           await _playerAnswerService.RequestStopAsync(gameID, roundNumber, user.ID);

            return Ok(new
            {
                Message = "STOP je aktiviran! Ostali igraci imaju jos 10 sekundi.",
                StopDuration = 10
            });
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

}