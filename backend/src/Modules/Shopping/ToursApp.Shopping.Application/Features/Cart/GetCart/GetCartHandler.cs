using ToursApp.Shopping.Application.Interfaces;

namespace ToursApp.Shopping.Application.Features.Cart.GetCart;

public class GetCartHandler
{
    private readonly ICartRepository _cartRepository;
    private readonly ITourCatalog _tourCatalog;
    private readonly IUserCatalog _userCatalog;

    public GetCartHandler(
        ICartRepository cartRepository,
        ITourCatalog tourCatalog,
        IUserCatalog userCatalog)
    {
        _cartRepository = cartRepository;
        _tourCatalog = tourCatalog;
        _userCatalog = userCatalog;
    }

    public async Task<CartResponse> Handle(GetCartQuery query)
    {
        var cartItems = await _cartRepository.GetByTouristIdAsync(query.TouristId);

        var tourIds = cartItems.Select(x => x.TourId).ToList();

        var tourInfos = await _tourCatalog.GetTourInfoAsync(tourIds);

        var items = tourInfos
            .Select(tour => new CartItemResponse(
                tour.TourId,
                tour.Name,
                tour.Price,
                tour.Date))
            .ToList();

        var totalPrice = items.Sum(x => x.Price);
        var userInfo = await _userCatalog.GetUserInfoAsync(query.TouristId);

        return new CartResponse(items, totalPrice, userInfo.BonusPoints);
    }
}