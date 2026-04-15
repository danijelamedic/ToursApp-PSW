namespace ToursApp.Users.Application.Interfaces;
public interface IPasswordHasher
{
    string Hash(string password);
}
