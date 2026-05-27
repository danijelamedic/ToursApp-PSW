namespace ToursApp.Shopping.Application.Features.Purchase.GetMyPurchasedTours;

public class PurchasedTourResponse
{
    public long TourId { get; set; }
    public string TourName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime PurchasedAt { get; set; }
    public DateTime TourDate { get; set; }
    public string Status { get; set; } = string.Empty;
}