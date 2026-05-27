using ToursApp.Shopping.Core.Domain.Purchase;

namespace ToursApp.Shopping.Application.Interfaces;

public interface IPurchaseRepository
{
    Task AddAsync(Purchase purchase);
    Task<IReadOnlyCollection<Purchase>> GetByTouristIdAsync(long touristId);
}