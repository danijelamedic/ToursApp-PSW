using ToursApp.Users.Application.Interfaces;

namespace ToursApp.Users.Application.Features.Administration.UnblockUser;

public class UnblockUserHandler
{
    private readonly IUserRepository _userRepository;

    public UnblockUserHandler(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task Handle(long userId)
    {
        var user = await _userRepository.GetByIdAsync(userId);

        if (user is null)
            throw new InvalidOperationException("User not found.");

        user.Unblock();

        await _userRepository.UpdateAsync(user);
    }
}