namespace ToursApp.Shopping.Application.Features.AddTourToCart;

public class AddTourToCartCommand
{
    public long TouristId { get; set; }
    public long TourId { get; set; }

    public AddTourToCartCommand(long touristId, long tourId)
    {
        TouristId = touristId;
        TourId = tourId;
    }
}