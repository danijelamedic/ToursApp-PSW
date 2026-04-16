using ToursApp.Users.Application.Interfaces;

namespace ToursApp.Users.Application.Features.Authentication.Login;

public class LoginHandler
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtGenerator _jwtGenerator;

    public LoginHandler(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IJwtGenerator jwtGenerator)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _jwtGenerator = jwtGenerator;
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

        if (user.IsBlocked)
        {
            return new LoginResult
            {
                Success = false,
                Error = "User is blocked"
            };
        }

        var isPasswordValid = _passwordHasher.Verify(command.Password, user.PasswordHash);

        if (!isPasswordValid)
        {
            user.RecordFailedLogin();

            await _userRepository.UpdateAsync(user);

            return new LoginResult
            {
                Success = false,
                Error = user.IsBlocked ? "User is blocked" : "Invalid username or password"
            };
        }

        user.ResetFailedLoginAttempts();
        await _userRepository.UpdateAsync(user);

        var token = _jwtGenerator.GenerateToken(
            user.Id,
            user.Username,
            user.Role.ToString());

        return new LoginResult
        {
            Success = true,
            Token = token,
            Role = user.Role
        };
    }
}