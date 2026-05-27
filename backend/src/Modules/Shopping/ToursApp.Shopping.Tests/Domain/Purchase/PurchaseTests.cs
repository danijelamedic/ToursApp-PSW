using ToursApp.Shopping.Core.Domain.Purchase;

namespace ToursApp.Shopping.Tests.Purchase;

public class PurchaseTests
{
    [Fact]
    public void Constructor_ShouldSetFinalPrice_WhenNoBonusPointsAreUsed()
    {
        var items = new List<PurchaseItem>
        {
            new PurchaseItem(1, "City tour", 1000, DateTime.UtcNow.AddDays(5)),
            new PurchaseItem(2, "Museum tour", 50, DateTime.UtcNow.AddDays(5))
        };

        var purchase = new Core.Domain.Purchase.Purchase(
            touristId: 1,
            originalPrice: 150,
            usedBonusPoints: 0,
            finalPrice: 150,
            items: items
        );

        Assert.Equal(150, purchase.OriginalPrice);
        Assert.Equal(0, purchase.UsedBonusPoints);
        Assert.Equal(150, purchase.FinalPrice);
        Assert.Equal(2, purchase.Items.Count);
    }

    [Fact]
    public void Constructor_ShouldAllowFinalPriceToBeZero_WhenBonusPointsCoverFullPrice()
    {
        var items = new List<PurchaseItem>
    {
        new PurchaseItem(1, "City tour", 100, DateTime.UtcNow.AddDays(5))
    };

        var purchase = new Core.Domain.Purchase.Purchase(
            touristId: 1,
            originalPrice: 100,
            usedBonusPoints: 100,
            finalPrice: 0,
            items: items
        );

        Assert.Equal(100, purchase.OriginalPrice);
        Assert.Equal(100, purchase.UsedBonusPoints);
        Assert.Equal(0, purchase.FinalPrice);
    }

    [Fact]
    public void Constructor_ShouldNotAllowNegativeFinalPrice()
    {
        var items = new List<PurchaseItem>
    {
        new PurchaseItem(1, "City tour", 100, DateTime.UtcNow.AddDays(5))
    };

        Assert.Throws<ArgumentException>(() =>
            new Core.Domain.Purchase.Purchase(
                touristId: 1,
                originalPrice: 100,
                usedBonusPoints: 150,
                finalPrice: -50,
                items: items
            ));
    }
}