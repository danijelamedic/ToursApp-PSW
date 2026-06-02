using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.API.Services;

public class PurchaseChecker : IPurchaseChecker
{
    private readonly IPurchaseRepository _purchaseRepository;

    public PurchaseChecker(IPurchaseRepository purchaseRepository)
    {
        _purchaseRepository = purchaseRepository;
    }

    public async Task<bool> HasPurchasedTourAsync(long touristId, long tourId)
    {
        return await _purchaseRepository.ExistsAsync(touristId, tourId);
    }
}