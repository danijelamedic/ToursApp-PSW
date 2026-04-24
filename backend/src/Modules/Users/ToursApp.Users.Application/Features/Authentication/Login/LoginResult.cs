using ToursApp.Users.Core.Domain.Users.Enums;

namespace ToursApp.Users.Application.Features.Authentication.Login;
public class LoginResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public string? Token { get; set; }
    public UserRole? Role { get; set; }
}