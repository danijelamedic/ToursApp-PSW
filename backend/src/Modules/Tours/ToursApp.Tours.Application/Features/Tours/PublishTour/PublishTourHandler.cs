using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.PublishTour;

public class PublishTourHandler
{
    private readonly ITourRepository _tourRepository;

    public PublishTourHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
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

            return PublishTourResult.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return PublishTourResult.Fail(ex.Message);
        }
    }
}