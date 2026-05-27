namespace ToursApp.Shopping.Core.Domain.Purchase;

public class PurchaseItem
{
    public long Id { get; private set; }
    public long PurchaseId { get; private set; }
    public long TourId { get; private set; }
    public string TourName { get; private set; }
    public decimal Price { get; private set; }
    public DateTime TourDate { get; private set; }

    protected PurchaseItem()
    {
        TourName = string.Empty;
    }

    public PurchaseItem(long tourId, string tourName, decimal price, DateTime tourDate)
    {
        if (tourId <= 0)
            throw new ArgumentException("Tour id must be valid.");

        if (string.IsNullOrWhiteSpace(tourName))
            throw new ArgumentException("Tour name is required.");

        if (price < 0)
            throw new ArgumentException("Price cannot be negative.");

        TourId = tourId;
        TourName = tourName;
        Price = price;
        TourDate = tourDate;
    }
}