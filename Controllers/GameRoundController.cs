using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameRoundController:ControllerBase
{
    private readonly GameRoundService _gameRoundService;
    private readonly AuthService _authService;
    public GameRoundController(GameRoundService gameRoundService, AuthService authService)
    {
        _gameRoundService=gameRoundService;
        _authService=authService;
    }
    [HttpGet("GetRounds/{gameID}")]
    public async Task<IActionResult> GetRounds([FromHeader(Name ="X-Token")]string? token, int gameID)
    {
        if(string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }
        var user=await _authService.GetUserByTokenAsync(token);
        if(user==null)
        {
            return Unauthorized();
        }
        try
        {
            var rounds=await _gameRoundService.GetRoundsAsync(gameID);
            return Ok(rounds);
        }
        catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("GetRoundByNumber/{gameID}/{roundNumber}")]
    public async Task<IActionResult> GetRoundByNumber([FromHeader(Name="X-Token")]string? token, int gameID, int roundNumber)
    {
        if(string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }
        var user=await _authService.GetUserByTokenAsync(token);
        if(user==null)
        {
            return Unauthorized();
        }
        try
        {
            var round=await _gameRoundService.GetByNumberAsync(gameID, roundNumber);
            if(round==null)
            {
                return NotFound("Runda ne postoji!");
            }
            return Ok(round);
        }
        catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("CreateNextRound/{gameID}")]
    public async Task<IActionResult> CreateNextRound([FromHeader(Name="X-Token")]string? token, int gameID)
    {
        if(string.IsNullOrEmpty(token))
        {
            return Unauthorized();
        }
        var user=await _authService.GetUserByTokenAsync(token);
        if(user==null)
        {
            return Unauthorized();
        }
        try
        {
            var round=await _gameRoundService.CreateNextRoundAsync(gameID);
            return Ok(round);
        }
        catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }

}