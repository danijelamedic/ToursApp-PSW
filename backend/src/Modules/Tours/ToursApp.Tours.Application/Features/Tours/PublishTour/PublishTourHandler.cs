using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.PublishTour;

public class PublishTourHandler
{
    private readonly ITourRepository _tourRepository;
    private readonly ITourRecommendationService _tourRecommendationService;

    public PublishTourHandler(ITourRepository tourRepository, ITourRecommendationService tourRecommendationService)
    {
        _tourRepository = tourRepository;
        _tourRecommendationService = tourRecommendationService;
    }

    public async Task<PublishTourResult> Handle(PublishTourCommand command)
    {
        var tour = await _tourRepository.GetByIdAsync(command.TourId);

        if (tour == null)
            return PublishTourResult.Fail("Tour not found.");

        if (tour.GuideId != command.GuideId)
            return PublishTourResult.Fail("Tour does not belong to guide.");

        try
        {
            tour.Publish();

            await _tourRepository.UpdateAsync(tour);

            await _tourRecommendationService.SendRecommendationsAsync(tour.Id);

            return PublishTourResult.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return PublishTourResult.Fail(ex.Message);
        }
    }
}