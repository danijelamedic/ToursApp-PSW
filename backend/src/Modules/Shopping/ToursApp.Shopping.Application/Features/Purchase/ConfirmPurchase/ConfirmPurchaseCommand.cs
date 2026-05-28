namespace ToursApp.Shopping.Application.Features.Purchase.ConfirmPurchase;

public class ConfirmPurchaseCommand 
{
    public long TouristId { get; set; }

    public bool UseBonusPoints { get; set; }
}