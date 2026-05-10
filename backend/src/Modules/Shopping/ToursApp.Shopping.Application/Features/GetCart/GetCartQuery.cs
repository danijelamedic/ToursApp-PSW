namespace ToursApp.Shopping.Application.Features.GetCart;

public class GetCartQuery
{
    public long TouristId { get; set; }

    public GetCartQuery(long touristId)
    {
        TouristId = touristId;
    }
}