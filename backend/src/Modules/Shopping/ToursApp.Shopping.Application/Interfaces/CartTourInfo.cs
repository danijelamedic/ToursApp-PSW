namespace ToursApp.Shopping.Application.Interfaces;

public class CartTourInfo
{
    public long TourId { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public DateTime Date { get; set; }

    public CartTourInfo(long tourId, string name, decimal price, DateTime date)
    {
        TourId = tourId;
        Name = name;
        Price = price;
        Date = date;
    }
}