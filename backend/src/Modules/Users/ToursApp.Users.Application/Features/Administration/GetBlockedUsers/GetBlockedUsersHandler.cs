using ToursApp.Users.Application.Interfaces;

namespace ToursApp.Users.Application.Features.Administration.GetBlockedUsers;

public class GetBlockedUsersHandler
{
    private readonly IUserRepository _userRepository;

    public GetBlockedUsersHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<List<BlockedUserDto>> Handle()
    {
        var users = await _userRepository.GetBlockedUsersAsync();

        return users.Select(user => new BlockedUserDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role,
            BlockCount = user.BlockCount
        }).ToList();
    }
}