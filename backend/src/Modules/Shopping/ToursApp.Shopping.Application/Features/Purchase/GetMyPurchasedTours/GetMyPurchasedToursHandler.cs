using ToursApp.Shopping.Application.Interfaces;

namespace ToursApp.Shopping.Application.Features.Purchase.GetMyPurchasedTours;

public class GetMyPurchasedToursHandler
{
    private readonly IPurchaseRepository _purchaseRepository;

    public GetMyPurchasedToursHandler(IPurchaseRepository purchaseRepository)
    {
        _purchaseRepository = purchaseRepository;
    }

    public async Task<IReadOnlyCollection<PurchasedTourResponse>> HandleAsync(long touristId)
    {
        var purchases = await _purchaseRepository.GetByTouristIdAsync(touristId);

        return purchases
            .SelectMany(purchase => purchase.Items.Select(item => new PurchasedTourResponse
            {
                TourId = item.TourId,
                TourName = item.TourName,
                Price = item.Price,
                PurchasedAt = purchase.PurchasedAt,
                TourDate = item.TourDate,
                Status = item.TourDate > DateTime.UtcNow ? "Upcoming" : "Finished"
            }))
            .ToList();
    }
}