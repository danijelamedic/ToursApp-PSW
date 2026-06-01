using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.TakeReplacement;

public class TakeReplacementHandler
{
    private readonly ITourRepository _tourRepository;

    public TakeReplacementHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<TakeReplacementResult> Handle(TakeReplacementCommand command)
    {
        var tour = await _tourRepository.GetByIdAsync(command.TourId);

        if (tour == null)
            return TakeReplacementResult.Fail("Tour not found.");

        if (tour.GuideId == command.GuideId)
            return TakeReplacementResult.Fail("Original guide cannot take replacement.");

        var guideTours = await _tourRepository.GetByGuideIdAsync(command.GuideId);

        var hasTourOnSameDate = guideTours.Any(guideTour =>
            guideTour.Date.Date == tour.Date.Date);

        if (hasTourOnSameDate)
            return TakeReplacementResult.Fail("Guide already has a tour on this date.");

        try
        {
            tour.TakeReplacement(command.GuideId);

            await _tourRepository.UpdateAsync(tour);

            return TakeReplacementResult.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return TakeReplacementResult.Fail(ex.Message);
        }
    }
}