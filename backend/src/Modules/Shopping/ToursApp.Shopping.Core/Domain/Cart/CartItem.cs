namespace ToursApp.Shopping.Core.Domain.Cart;

public class CartItem
{
    public long Id { get; private set; }
    public long TouristId { get; private set; }
    public long TourId { get; private set; }
    public DateTime AddedAt { get; private set; }

    private CartItem() { }

    public CartItem(long touristId, long tourId)
    {
        TouristId = touristId;
        TourId = tourId;
        AddedAt = DateTime.UtcNow;
    }
}