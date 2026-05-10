namespace ToursApp.Shopping.Application.Features.GetCart;

public class CartResponse
{
    public IReadOnlyCollection<CartItemResponse> Items { get; set; }
    public decimal TotalPrice { get; set; }

    public CartResponse(
        IReadOnlyCollection<CartItemResponse> items,
        decimal totalPrice)
    {
        Items = items;
        TotalPrice = totalPrice;
    }
}