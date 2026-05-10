namespace ToursApp.Tours.Application.Features.Tours.GetPublishedTours;

public class GetPublishedTourResult
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Difficulty { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
    public long GuideId { get; set; }
    public List<GetPublishedTourKeyPointResult> KeyPoints { get; set; } = new();
}

public class GetPublishedTourKeyPointResult
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}