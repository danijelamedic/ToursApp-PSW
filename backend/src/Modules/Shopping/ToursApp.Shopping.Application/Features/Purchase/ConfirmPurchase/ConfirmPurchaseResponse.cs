namespace ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;

public class ConfirmPurchaseResponse
{
    public long PurchaseId { get; set; }

    public decimal OriginalPrice { get; set; }

    public decimal UsedBonusPoints { get; set; }

    public decimal FinalPrice { get; set; }

    public string Message { get; set; } = string.Empty;
}