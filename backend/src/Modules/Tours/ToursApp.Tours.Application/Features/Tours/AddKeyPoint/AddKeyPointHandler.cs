using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Features.Tours.AddKeyPoint;

public class AddKeyPointHandler
{
    private readonly ITourRepository _tourRepository;

    public AddKeyPointHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<AddKeyPointResult> Handle(AddKeyPointCommand command)
    {
        var tour = await _tourRepository.GetByIdAsync(command.TourId);

        if (tour == null)
            return AddKeyPointResult.Fail("Tour not found.");

        if (tour.GuideId != command.GuideId)
            return AddKeyPointResult.Fail("Tour does not belong to guide.");

        if (string.IsNullOrWhiteSpace(command.Name))
            return AddKeyPointResult.Fail("Key point name is required.");

        try
        {
            var keyPoint = new KeyPoint(
                command.Name,
                command.Description,
                command.ImageUrl,
                command.Latitude,
                command.Longitude,
                command.TourId
            );

            await _tourRepository.AddKeyPointAsync(keyPoint);

            return AddKeyPointResult.Ok();
        }
        catch (ArgumentException ex)
        {
            return AddKeyPointResult.Fail(ex.Message);
        }
    }
}