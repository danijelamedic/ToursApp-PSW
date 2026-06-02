using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.GetReplacementRequests;

public class GetReplacementRequestsHandler
{
    private readonly ITourRepository _tourRepository;

    public GetReplacementRequestsHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<GetReplacementRequestsResult> Handle()
    {
        var tours = await _tourRepository.GetReplacementRequestedAsync();

        var requests = tours
            .Select(tour => new ReplacementRequestModel
            {
                Id = tour.Id,
                Name = tour.Name,
                Date = tour.Date,
                Price = tour.Price,
                GuideId = tour.GuideId
            })
            .ToList();

        return GetReplacementRequestsResult.Ok(requests);
    }
}