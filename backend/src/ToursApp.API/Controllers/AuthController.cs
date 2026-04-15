using Microsoft.AspNetCore.Mvc;
using ToursApp.API.DTOs;
using ToursApp.Users.Application.Features.Authentication.Register;

namespace ToursApp.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly RegisterTouristHandler _registerTouristHandler;

    public AuthController(RegisterTouristHandler registerTouristHandler)
    {
        _registerTouristHandler = registerTouristHandler;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterTouristRequest request)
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
}