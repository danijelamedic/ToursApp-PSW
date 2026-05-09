namespace ToursApp.Tours.Application.Features.Tours.AddKeyPoint;

public class AddKeyPointCommand
{
    public long TourId { get; set; }
    public long GuideId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}