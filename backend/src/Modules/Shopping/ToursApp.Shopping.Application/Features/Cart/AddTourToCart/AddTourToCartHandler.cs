using ToursApp.Shopping.Application.Interfaces;
using ToursApp.Shopping.Core.Domain.Cart;

namespace ToursApp.Shopping.Application.Features.Cart.AddTourToCart;

public class AddTourToCartHandler
{
    private readonly ICartRepository _cartRepository;
    private readonly IPurchaseRepository _purchaseRepository;
    private readonly ITourCatalog _tourCatalog;

    public AddTourToCartHandler(
        ICartRepository cartRepository,
        ITourCatalog tourCatalog,
        IPurchaseRepository purchaseRepository)
    {
        _cartRepository = cartRepository;
        _tourCatalog = tourCatalog;
        _purchaseRepository = purchaseRepository;
    }

    public async Task Handle(AddTourToCartCommand command)
    {
        var isPublished = await _tourCatalog.IsPublishedAsync(command.TourId);

        if (!isPublished)
        {
            throw new InvalidOperationException("Only published tours can be added to cart.");
        }
        var alreadyPurchased = await _purchaseRepository.ExistsAsync(
            command.TouristId,
            command.TourId);

        if (alreadyPurchased)
        {
            throw new InvalidOperationException("You have already purchased this tour.");
        }

        var alreadyExists = await _cartRepository.ExistsAsync(
            command.TouristId,
            command.TourId);

        if (alreadyExists)
        {
            throw new InvalidOperationException("Tour is already in cart.");
        }

        var cartItem = new CartItem(command.TouristId, command.TourId);

        await _cartRepository.AddAsync(cartItem);
    }
}