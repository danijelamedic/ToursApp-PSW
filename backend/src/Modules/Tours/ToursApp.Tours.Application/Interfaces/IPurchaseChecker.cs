namespace ToursApp.Tours.Application.Interfaces;

public interface IPurchaseChecker
{
    Task<bool> HasPurchasedTourAsync(long touristId, long tourId);
}