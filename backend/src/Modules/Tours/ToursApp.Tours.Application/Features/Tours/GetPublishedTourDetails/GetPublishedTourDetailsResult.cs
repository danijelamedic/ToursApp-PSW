namespace ToursApp.Tours.Application.Features.Tours.GetPublishedTourDetails;

public class GetPublishedTourDetailsResult
{
    public bool Success { get; set; }
    public string? Error { get; set; }
    public TourDetailsModel? Tour { get; set; }

    public static GetPublishedTourDetailsResult Ok(TourDetailsModel tour)
    {
        return new GetPublishedTourDetailsResult
        {
            Success = true,
            Tour = tour
        };
    }

    public static GetPublishedTourDetailsResult Fail(string error)
    {
        return new GetPublishedTourDetailsResult
        {
            Success = false,
            Error = error
        };
    }
}

public class TourDetailsModel
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;

    public List<KeyPointDetailsModel> KeyPoints { get; set; } = new();
}

public class KeyPointDetailsModel
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}