namespace ToursApp.Tours.Core.Domain.Tours;

public class TourRating
{
    public long Id { get; private set; }
    public long TourId { get; private set; }
    public long TouristId { get; private set; }
    public int Rating { get; private set; }
    public string? Comment { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private TourRating() { }

    public TourRating(long tourId, long touristId, int rating, string? comment)
    {
        if (tourId <= 0)
            throw new ArgumentException("Tour id is required.");

        if (touristId <= 0)
            throw new ArgumentException("Tourist id is required.");

        if (rating < 1 || rating > 5)
            throw new ArgumentException("Rating must be between 1 and 5.");

        if ((rating == 1 || rating == 2) && string.IsNullOrWhiteSpace(comment))
            throw new ArgumentException("Comment is required for ratings 1 and 2.");

        TourId = tourId;
        TouristId = touristId;
        Rating = rating;
        Comment = comment;
        CreatedAt = DateTime.UtcNow;
    }
}