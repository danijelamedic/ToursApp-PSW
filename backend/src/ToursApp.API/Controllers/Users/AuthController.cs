using Microsoft.AspNetCore.Mvc;
using ToursApp.API.DTOs;
using ToursApp.Users.Application.Features.Authentication.Register;
using ToursApp.Users.Application.Features.Authentication.Login;

namespace ToursApp.API.Controllers.Users;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterTouristHandler _registerTouristHandler;
    private readonly LoginHandler _loginHandler;

    public AuthController(RegisterTouristHandler registerTouristHandler, LoginHandler loginHandler)
    {
        _registerTouristHandler = registerTouristHandler;
        _loginHandler = loginHandler;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterTouristRequestDTO request)
    {
        var command = new RegisterTouristCommand
        {
            Username = request.Username,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Interests = request.Interests,
            WantsRecommendations = request.WantsRecommendations
        };

        var result = await _registerTouristHandler.Handle(command);

        if (!result.Success)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new { message = "Registration successful" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDTO request)
    {
        var command = new LoginCommand
        {
            Username = request.Username,
            Password = request.Password
        };

        var result = await _loginHandler.Handle(command);

        if (!result.Success)
        {
            return BadRequest(new { error = result.Error });
        }

        return Ok(new
        {
            message = "Login successful",
            token = result.Token,
            role = result.Role
        });
    }
}