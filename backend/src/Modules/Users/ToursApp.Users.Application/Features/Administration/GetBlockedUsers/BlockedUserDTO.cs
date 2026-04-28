using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Application.Features.Administration.GetBlockedUsers;

public class BlockedUserDto
{
    public long Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public int BlockCount { get; set; }
}