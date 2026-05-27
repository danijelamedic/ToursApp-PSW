using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Core.Domain.Purchase;

namespace ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;

public class ConfirmPurchaseHandler
{
    private readonly ICartRepository _cartRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IUserBonusPointsService _userBonusPointsService;
    private readonly ITourCatalog _tourCatalog;

    public ConfirmPurchaseHandler(
        ICartRepository cartRepository,
        IPurchaseRepository purchaseRepository,
        IUserBonusPointsService userBonusPointsService,
        ITourCatalog tourCatalog)
    {
        _cartRepository = cartRepository;
        _purchaseRepository = purchaseRepository;
        _userBonusPointsService = userBonusPointsService;
        _tourCatalog = tourCatalog;
    }

    public async Task<ConfirmPurchaseResponse> HandleAsync(ConfirmPurchaseCommand command)
    {
        var cartItems = await _cartRepository.GetByTouristIdAsync(command.TouristId);

        if (cartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        var tourIds = cartItems.Select(item => item.TourId).ToList();
        var tourInfos = await _tourCatalog.GetTourInfoAsync(tourIds);

        var originalPrice = tourInfos.Sum(tour => tour.Price);

        var availableBonusPoints = command.UseBonusPoints
            ? await _userBonusPointsService.GetBonusPointsAsync(command.TouristId)
            : 0;

        var usedBonusPoints = Math.Min(originalPrice, availableBonusPoints);
        var finalPrice = originalPrice - usedBonusPoints;

        var purchaseItems = tourInfos
            .Select(tour => new PurchaseItem(tour.TourId, tour.Name, tour.Price, tour.Date))
            .ToList();

        var purchase = new Core.Domain.Purchase.Purchase(
            command.TouristId,
            originalPrice,
            usedBonusPoints,
            finalPrice,
            purchaseItems
        );

        await _purchaseRepository.AddAsync(purchase);

        if (usedBonusPoints > 0)
            await _userBonusPointsService.UseBonusPointsAsync(command.TouristId, usedBonusPoints);

        foreach (var cartItem in cartItems)
            await _cartRepository.DeleteAsync(cartItem);

        return new ConfirmPurchaseResponse
        {
            PurchaseId = purchase.Id,
            OriginalPrice = originalPrice,
            UsedBonusPoints = usedBonusPoints,
            FinalPrice = finalPrice,
            Message = "Purchase confirmed successfully."
        };
    }
}