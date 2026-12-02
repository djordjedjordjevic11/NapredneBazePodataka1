using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly AuthService _authService;

    public UserController(AuthService authService)
    {
        _authService = authService;
    }
    [HttpPost("Register")]
    public async Task<ActionResult> Register([FromBody] UserRegisterDTO r)
    {
        try
        {
            var user = await _authService.RegisterAsync(r);
            if (user == null)
            {
                return BadRequest("Neuspesna prijava!");
            }
            else
            {
                return Ok("Uspesno ste se prijavili");
            }
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
    [HttpPost("LoginUser")]
    public async Task<IActionResult> Login([FromBody] UserLoginDTO d)
    {
        var token = await _authService.LoginAsync(d);
        if (token == null)
        {
            return BadRequest("Nevalidna lozinka ili korisnicko ime");
        }

        return Ok(new { token });
    }
    [HttpGet("GetData")]
    public async Task<IActionResult> GetData([FromHeader(Name="X-Token")] string? token)
    {
       // var token = GetToken();

        if (token == null)
        {
            return Unauthorized();
        }

        var user = await _authService.GetUserByTokenAsync(token);
        if (user == null)
        {
            return Unauthorized();
        }
        return Ok(new
        {
            user.ID,
            user.Name,
            user.LastName,
            user.UserName,
            user.TotalPoints,
            user.GamesPlayed,
            user.CreatedAt
        });
    }
    [HttpPost("LogOut")]
    public async Task<IActionResult>LogOut([FromHeader(Name ="X-Token")]string token)
    {
        if(string.IsNullOrEmpty(token))
        {
            return  Unauthorized();
        }
        await _authService.LogOutAsync(token);
        return Ok("Uspesna odjava!");
    }
    private string? GetToken()
    {
        return Request.Headers["X-Token"].FirstOrDefault();
    }
}