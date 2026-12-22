using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GameController : ControllerBase
{
    private readonly GameService _gameService;
    private readonly AuthService _authService;

    public GameController(GameService gameService, AuthService authService)
    {
        _gameService = gameService;
        _authService = authService;
    }
    [HttpPost("CreateGame")]
    public async Task<IActionResult> CreateGame([FromHeader(Name = "X-Token")] string? token, [FromBody] string name)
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
            var game = await _gameService.CreateGameAsync(user.ID, name);
            return Ok(game);
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("JoinInGame")]
    public async Task<ActionResult> JoinInGame([FromHeader(Name = "X-Token")] string? token, int gameID)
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
            await _gameService.JoinGameAsync(gameID, user.ID);
            return Ok("Uspesno ste se pridruzili partiji!");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("StartGame")]
    public async Task<ActionResult> StartGame([FromHeader(Name = "X-Token")] string? token, int gameID)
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
            await _gameService.StartGameAsync(gameID, user.ID);
            return Ok("Usepsno pokrenuta igra!");
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("GetAvailableGames")]
    public async Task<IActionResult> GetAvailableGames(
    [FromHeader(Name = "X-Token")] string? token)
    {
        if (string.IsNullOrEmpty(token))
            return Unauthorized();

        var user = await _authService.GetUserByTokenAsync(token);

        if (user == null)
            return Unauthorized();

        var games = await _gameService.GetAvailableGamesAsync();

        return Ok(games);
    }
}