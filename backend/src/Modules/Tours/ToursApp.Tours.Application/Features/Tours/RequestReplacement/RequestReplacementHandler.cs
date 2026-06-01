using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.RequestReplacement;

public class RequestReplacementHandler
{
    private readonly ITourRepository _tourRepository;

    public RequestReplacementHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<RequestReplacementResult> Handle(RequestReplacementCommand command)
    {
        var tour = await _tourRepository.GetByIdAsync(command.TourId);

        if (tour == null)
            return RequestReplacementResult.Fail("Tour not found.");

        if (tour.GuideId != command.GuideId)
            return RequestReplacementResult.Fail("Tour does not belong to guide.");

        try
        {
            tour.RequestReplacement(command.GuideId);

            await _tourRepository.UpdateAsync(tour);

            return RequestReplacementResult.Ok();
        }
        catch (InvalidOperationException ex)
        {
            return RequestReplacementResult.Fail(ex.Message);
        }
    }
}