using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using NapredneBazePodataka1.Hubs;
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
    private readonly IHubContext<GameHub> _hubContext;
    public GameRoundController(GameRoundService gameRoundService, AuthService authService, GameService gameService, ScoringService scoringService, PlayerAnswerService playerAnswerService, IHubContext<GameHub> hubContext)
    {
        _gameRoundService = gameRoundService;
        _authService = authService;
        _gameService = gameService;
        _scoringService = scoringService;
        _playerAnswerService = playerAnswerService;
        _hubContext = hubContext;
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
            await _playerAnswerService.RequestStopAsync(
        gameID,
        roundNumber,
        user.ID
    );

            var stopEndsAt = await _playerAnswerService.GetStopEndsAtAsync(
                gameID,
                roundNumber
            );

            if (stopEndsAt == null)
                return BadRequest("Nije moguće pročitati STOP vreme!");

            var response = new
            {
                message = "STOP je aktiviran!",
                stoppedBy = user.UserName,
                stopEndsAt = stopEndsAt.Value
            };

            await _hubContext.Clients
                .Group($"game_{gameID}")
                .SendAsync("StopActivated", response);

            return Ok(response);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }

}