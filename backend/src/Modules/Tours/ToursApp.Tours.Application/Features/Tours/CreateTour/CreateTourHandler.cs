using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Features.Tours.CreateTour;

public class CreateTourHandler
{
    private readonly ITourRepository _tourRepository;

    public CreateTourHandler(ITourRepository tourRepository)
    {
        _tourRepository = tourRepository;
    }

    public async Task<CreateTourResult> Handle(CreateTourCommand command)
    {
        try
        {
            var tour = new Tour(
                command.Name,
                command.Description,
                command.Difficulty,
                command.Category,
                command.Price,
                command.Date,
                command.GuideId);

            await _tourRepository.AddAsync(tour);

            return CreateTourResult.Ok(tour.Id);
        }
        catch (ArgumentException ex)
        {
            return CreateTourResult.Fail(ex.Message);
        }
    }
}