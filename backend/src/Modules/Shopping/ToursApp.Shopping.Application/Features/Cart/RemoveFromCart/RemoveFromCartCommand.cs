namespace ToursApp.Shopping.Application.Features.Cart.RemoveFromCart;

public class RemoveFromCartCommand
{
    public long TouristId { get; set; }
    public long TourId { get; set; }

    public RemoveFromCartCommand(long touristId, long tourId)
    {
        TouristId = touristId;
        TourId = tourId;
    }
}