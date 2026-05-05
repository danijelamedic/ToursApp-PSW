namespace ToursApp.Tours.Core.Domain.Tours;

public class KeyPoint
{
    public long Id { get; private set; }

    public string Name { get; private set; }
    public string Description { get; private set; }
    public string ImageUrl { get; private set; }
    public double Latitude { get; private set; }
    public double Longitude { get; private set; }
    public long TourId { get; private set; }
    public Tour Tour { get; private set; } = null!;

    private KeyPoint()
    {
        Name = string.Empty;
        Description = string.Empty;
        ImageUrl = string.Empty;
    }

    public KeyPoint(
        string name,
        string description,
        string imageUrl,
        double latitude,
        double longitude,
        long tourId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Key point name is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Key point description is required.");

        if (string.IsNullOrWhiteSpace(imageUrl))
            throw new ArgumentException("Key point image is required.");

        if (tourId <= 0)
            throw new ArgumentException("Tour id is required.");

        Name = name;
        Description = description;
        ImageUrl = imageUrl;
        Latitude = latitude;
        Longitude = longitude;
        TourId = tourId;
    }
}