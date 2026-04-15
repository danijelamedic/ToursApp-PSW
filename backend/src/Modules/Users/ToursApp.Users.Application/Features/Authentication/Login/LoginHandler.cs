using ToursApp.Users.Application.Interfaces;

namespace ToursApp.Users.Application.Features.Authentication.Login;

public class LoginHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public LoginHandler(IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<LoginResult> Handle(LoginCommand command)
    {
        if (string.IsNullOrWhiteSpace(command.Username))
        {
            return new LoginResult
            {
                Success = false,
                Error = "Username is required"
            };
        }

        if (string.IsNullOrWhiteSpace(command.Password))
        {
            return new LoginResult
            {
                Success = false,
                Error = "Password is required"
            };
        }

        var user = await _userRepository.GetByUsernameAsync(command.Username);

        if (user == null)
        {
            return new LoginResult
            {
                Success = false,
                Error = "Invalid username or password"
            };
        }

        var isPasswordValid = _passwordHasher.Verify(command.Password, user.PasswordHash);

        if (!isPasswordValid)
        {
            return new LoginResult
            {
                Success = false,
                Error = "Invalid username or password"
            };
        }

        return new LoginResult
        {
            Success = true,
            Error = null
        };
    }
}