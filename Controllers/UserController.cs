using Microsoft.AspNetCore.Mvc;
using NapredneBazePodataka1.DTOs;
using NapredneBazePodataka1.Services;

namespace NapredneBazePodataka1.Controllers;

public class UserController:ControllerBase
{
    private readonly AuthService _authService;

    public UserController(AuthService authService)
    {
        _authService=authService;
    }
    [HttpPost("Register")]
    public async Task<ActionResult> Register([FromBody] UserRegisterDTO r)
    {
        try
        {
            var user=await _authService.RegisterAsync(r);
            if(user==null)
            {
                return BadRequest("Neuspesna prijava!");
            }
            else
            {
                return Ok("Uspesno ste se prijavili");
            }
        }
        catch(Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}