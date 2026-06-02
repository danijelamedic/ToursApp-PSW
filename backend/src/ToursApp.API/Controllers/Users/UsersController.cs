using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using ToursApp.Users.Application.Interfaces;
using ToursApp.Users.Core.Domain.Users;
using ToursApp.Users.Core.Domain.Users.Enums;
using ToursApp.API.DTOs;

namespace ToursApp.API.Controllers.Users;

[ApiController]
[Route("api/users")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    private long GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (string.IsNullOrEmpty(userIdClaim))
            throw new UnauthorizedAccessException("User id not found in token.");

        return long.Parse(userIdClaim);
    }

    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = GetCurrentUserId();

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            return NotFound(new { error = "User not found." });

        return Ok(new
        {
            user.FirstName,
            user.LastName,
            user.Email,
            Interests = user.Interests.Select(i => i.Interest.ToString()).ToList(),
            user.WantsRecommendations
        });
    }


    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateMyProfileRequestDTO request)
    {
        var userId = GetCurrentUserId();

        var user = await _userRepository.GetByIdAsync(userId);

        if (user == null)
            return NotFound(new { error = "User not found." });

        var interests = request.Interests
            .Select(interest => new UserInterest(user.Id, interest))
            .ToList();

        user.UpdateProfile(interests, request.WantsRecommendations);

        await _userRepository.UpdateAsync(user);

        return Ok(new { message = "Profile updated successfully." });
    }
}