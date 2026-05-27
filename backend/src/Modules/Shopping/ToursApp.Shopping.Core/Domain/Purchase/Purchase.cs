namespace ToursApp.Shopping.Core.Domain.Purchase;

public class Purchase
{
    public long Id { get; private set; }
    public long TouristId { get; private set; }
    public DateTime PurchasedAt { get; private set; }
    public decimal OriginalPrice { get; private set; }
    public decimal UsedBonusPoints { get; private set; }
    public decimal FinalPrice { get; private set; }
    public List<PurchaseItem> Items { get; private set; }
    public bool ReminderSent { get; private set; }

    protected Purchase()
    {
        Items = new List<PurchaseItem>();
    }

    public Purchase(
        long touristId,
        decimal originalPrice,
        decimal usedBonusPoints,
        decimal finalPrice,
        List<PurchaseItem> items)
    {

        if (touristId <= 0)
            throw new ArgumentException("Tourist id must be valid.");

        if (originalPrice < 0)
            throw new ArgumentException("Original price cannot be negative.");

        if (usedBonusPoints < 0)
            throw new ArgumentException("Used bonus points cannot be negative.");

        if (finalPrice < 0)
            throw new ArgumentException("Final price cannot be negative.");

        if (items == null || items.Count == 0)
            throw new ArgumentException("Purchase must contain at least one item.");

        TouristId = touristId;
        PurchasedAt = DateTime.UtcNow;

        OriginalPrice = originalPrice;
        UsedBonusPoints = usedBonusPoints;
        FinalPrice = finalPrice;

        Items = items ?? new List<PurchaseItem>();
    }

    public void MarkReminderAsSent()
    {
        ReminderSent = true;
    }
}