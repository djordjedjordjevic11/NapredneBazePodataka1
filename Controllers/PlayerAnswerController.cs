using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.Services;
using NapredneBazePodataka1.Models;

namespace NapredneBazePodataka1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlayerAnswerController:ControllerBase
{
    private readonly PlayerAnswerService _playerAnswerService;
    private readonly AuthService _authService;
    public PlayerAnswerController(PlayerAnswerService playerAnswerService, AuthService authService)
    {
        _playerAnswerService=playerAnswerService;
        _authService=authService;
    }
    [HttpPost("SaveAnswers")]
    public async Task<IActionResult>SaveAnswers([FromHeader(Name="X-Token")]string? token, [FromBody] PlayerAnswers answers)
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
            answers.UserID=user.ID;
            await _playerAnswerService.SaveAnswersAsync(answers);
            return Ok("Odgovori su sacuvani!");
        }
        catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpGet("GetAllAnswers/{gameID}/{roundID}")]
    public async Task<IActionResult> GetAllAnswers([FromHeader(Name="X-Token")]string? token, int gameID, int roundID)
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
            var answers=await _playerAnswerService.GetAllAnswersAsync(gameID, roundID);
            return Ok(answers);
        }
        catch(KeyNotFoundException e)
        {
            return BadRequest(e.Message);
        }
        catch(InvalidOperationException y)
        {
            return BadRequest(y.Message);
        }
    }
    [HttpPost("StopGame/{gameID}/{roundID}")]
    public async Task<IActionResult>StopGame([FromHeader(Name="X-Token")]string?token, int gameID, int roundID)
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
            await _playerAnswerService.StopRoundAsync(gameID, roundID, user.ID);
            return Ok("Zaustavljena igra!");
        }
        catch(InvalidOperationException e)
        {
            return BadRequest(e.Message);
        }
        catch(KeyNotFoundException z)
        {
            return BadRequest(z.Message);
        }
    }
}