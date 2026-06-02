namespace ToursApp.Tours.Application.Tours.CreateTourRating;

public record CreateTourRatingCommand(
    long TourId,
    long TouristId,
    int Rating,
    string? Comment
);