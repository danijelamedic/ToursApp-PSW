namespace ToursApp.Shopping.Application.Interfaces;

public interface IUserCatalog
{
    Task<UserInfo?> GetUserInfoAsync(long userId);
}