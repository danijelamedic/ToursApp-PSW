using ToursApp.Shopping.Application.Interfaces;

namespace ToursApp.Shopping.Application.Features.Cart.RemoveFromCart;

public class RemoveFromCartHandler
{
    private readonly ICartRepository _cartRepository;

    public RemoveFromCartHandler(ICartRepository cartRepository)
    {
        _cartRepository = cartRepository;
    }

    public async Task Handle(RemoveFromCartCommand command)
    {
        var cartItem = await _cartRepository.GetAsync(
            command.TouristId,
            command.TourId);

        if (cartItem is null)
        {
            throw new InvalidOperationException("Tour is not in cart.");
        }

        await _cartRepository.DeleteAsync(cartItem);
    }
}