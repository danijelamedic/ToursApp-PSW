using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Core.Domain.Purchase;
using ToursApp.BuildingBlocks.Core.Emails;

namespace ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;

public class ConfirmPurchaseHandler
{
    private readonly ICartRepository _cartRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly IUserBonusPointsService _userBonusPointsService;
    private readonly IEmailService _emailService;
    private readonly ITourCatalog _tourCatalog;
    private readonly IUserCatalog _userCatalog;
    

    public ConfirmPurchaseHandler(
        ICartRepository cartRepository,
        IPurchaseRepository purchaseRepository,
        IUserBonusPointsService userBonusPointsService,
        ITourCatalog tourCatalog,
        IEmailService emailService,
        IUserCatalog userCatalog)
    {
        _cartRepository = cartRepository;
        _purchaseRepository = purchaseRepository;
        _userBonusPointsService = userBonusPointsService;
        _tourCatalog = tourCatalog;
        _emailService = emailService;
        _userCatalog = userCatalog;
    }

    public async Task<ConfirmPurchaseResponse> HandleAsync(ConfirmPurchaseCommand command)
    {
        var cartItems = await _cartRepository.GetByTouristIdAsync(command.TouristId);

        if (cartItems.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        var tourIds = cartItems.Select(item => item.TourId).ToList();

        foreach (var tourId in tourIds)
        {
            var alreadyPurchased = await _purchaseRepository.ExistsAsync(command.TouristId, tourId);

            if (alreadyPurchased)
            {
                throw new InvalidOperationException("You have already purchased one of the tours in your cart.");
            }
        }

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

        var user = await _userCatalog.GetUserInfoAsync(command.TouristId);

        if (user is not null)
        {
            var emailBody = "You have successfully purchased the following tours:\n\n";

            foreach (var tour in tourInfos)
            {
                emailBody +=
                    $"Tour: {tour.Name}\n" +
                    $"Date: {tour.Date:dd.MM.yyyy. HH:mm}\n" +
                    $"Price: {tour.Price}\n\n";
            }

            emailBody +=
                $"Original price: {originalPrice}\n" +
                $"Used bonus points: {usedBonusPoints}\n" +
                $"Final price: {finalPrice}";

            await _emailService.SendEmailAsync(
                user.Email,
                "Purchase confirmation",
                emailBody);
        }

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