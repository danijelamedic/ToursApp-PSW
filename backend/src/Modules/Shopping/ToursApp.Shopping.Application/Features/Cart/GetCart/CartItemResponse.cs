namespace ToursApp.Shopping.Application.Features.Cart.GetCart;

public class CartItemResponse
{
    public long TourId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }

    public CartItemResponse(long tourId, string name, decimal price, DateTime date)
    {
        TourId = tourId;
        Name = name;
        Price = price;
        Date = date;
    }
}