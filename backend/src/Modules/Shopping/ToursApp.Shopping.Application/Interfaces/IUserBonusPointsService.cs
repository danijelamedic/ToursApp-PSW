namespace ToursApp.Shopping.Application.Interfaces;

public interface IUserBonusPointsService
{
    Task<decimal> GetBonusPointsAsync(long touristId);
    Task UseBonusPointsAsync(long touristId, decimal points);
    Task AddBonusPointsAsync(long touristId, decimal points);
}