using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.GetPublishedTours;

public class GetPublishedToursHandler
{
    private readonly ITourRepository _tourRepository;

    public GetPublishedToursHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<List<GetPublishedTourResult>> Handle()
    {
        var tours = await _tourRepository.GetPublishedAsync();

        return tours.Select(tour => new GetPublishedTourResult
        {
            Id = tour.Id,
            Name = tour.Name,
            Description = tour.Description,
            Difficulty = tour.Difficulty.ToString(),
            Category = tour.Category.ToString(),
            Price = tour.Price,
            Date = tour.Date,
            Status = tour.Status.ToString(),
            GuideId = tour.GuideId,
            KeyPoints = tour.KeyPoints.Select(kp => new GetPublishedTourKeyPointResult
            {
                Id = kp.Id,
                Name = kp.Name,
                Description = kp.Description,
                ImageUrl = kp.ImageUrl,
                Latitude = kp.Latitude,
                Longitude = kp.Longitude
            }).ToList()
        }).ToList();
    }
}