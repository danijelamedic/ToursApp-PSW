using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToursApp.Users.Application.Features.Administration.GetBlockedUsers;
using ToursApp.Users.Application.Features.Administration.UnblockUser;

namespace ToursApp.API.Controllers.Users;

[ApiController]
[Route("api/admin/users")]
[Authorize(Roles = "Admin")]
public class AdminUsersController : ControllerBase
{
    private readonly GetBlockedUsersHandler _getBlockedUsersHandler;
    private readonly UnblockUserHandler _unblockUserHandler;

    public AdminUsersController(
        GetBlockedUsersHandler getBlockedUsersHandler,
        UnblockUserHandler unblockUserHandler)
    {
        _getBlockedUsersHandler = getBlockedUsersHandler;
        _unblockUserHandler = unblockUserHandler;
    }

    [HttpGet("blocked")]
    public async Task<IActionResult> GetBlockedUsers()
    {
        var users = await _getBlockedUsersHandler.Handle();
        return Ok(users);
    }

    [HttpPut("{id:long}/unblock")]
    public async Task<IActionResult> UnblockUser(long id)
    {
        try
        {
            await _unblockUserHandler.Handle(id);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}