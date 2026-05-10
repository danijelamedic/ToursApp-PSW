using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Application.Features.Tours.GetPublishedTourDetails;

public class GetPublishedTourDetailsHandler
{
    private readonly ITourRepository _tourRepository;

    public GetPublishedTourDetailsHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<GetPublishedTourDetailsResult> Handle(long tourId)
    {
        var tour = await _tourRepository.GetByIdAsync(tourId);

        if (tour == null)
        {
            return GetPublishedTourDetailsResult.Fail("Tour is not available.");
        }

        if (tour.Status != TourStatus.Published)
        {
            return GetPublishedTourDetailsResult.Fail("Tour is not available.");
        }

        if (tour.Date <= DateTime.UtcNow)
        {
            return GetPublishedTourDetailsResult.Fail("Tour is not available.");
        }

        var result = new TourDetailsModel
        {
            Id = tour.Id,
            Name = tour.Name,
            Description = tour.Description,
            Difficulty = tour.Difficulty.ToString(),
            Category = tour.Category.ToString(),
            Price = tour.Price,
            Date = tour.Date,
            Status = tour.Status.ToString(),

            KeyPoints = tour.KeyPoints
                .Select(kp => new KeyPointDetailsModel
                {
                    Id = kp.Id,
                    Name = kp.Name,
                    Description = kp.Description,
                    ImageUrl = kp.ImageUrl,
                    Latitude = kp.Latitude,
                    Longitude = kp.Longitude
                })
                .ToList()
        };

        return GetPublishedTourDetailsResult.Ok(result);
    }
}