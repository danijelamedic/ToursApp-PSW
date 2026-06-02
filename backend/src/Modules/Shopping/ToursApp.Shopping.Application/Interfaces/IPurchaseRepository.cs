using ToursApp.Shopping.Core.Domain.Purchase;

namespace ToursApp.Shopping.Application.Interfaces;

public interface IPurchaseRepository
{
    Task AddAsync(Purchase purchase);
    Task<IReadOnlyCollection<Purchase>> GetByTouristIdAsync(long touristId);
    Task<List<Purchase>> GetPurchasesWithoutReminderAsync();
    Task UpdateAsync(Purchase purchase);
    Task<bool> ExistsAsync(long touristId, long tourId);
    Task<List<long>> GetTouristIdsByTourIdAsync(long tourId);
}