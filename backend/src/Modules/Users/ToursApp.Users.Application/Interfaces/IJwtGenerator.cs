namespace ToursApp.Users.Application.Interfaces;
public interface IJwtGenerator
{
    string GenerateToken(long userId, string username, string role);
}