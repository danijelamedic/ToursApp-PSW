using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;

public class GetGuideTourProblemsHandler
{
    private readonly ITourProblemRepository _repository;
    private readonly ITourRepository _tourRepository;

    public GetGuideTourProblemsHandler(
        ITourProblemRepository repository,
        ITourRepository tourRepository)
    {
        _repository = repository;
        _tourRepository = tourRepository;
    }

    public async Task<GetGuideTourProblemsResult> Handle(GetGuideTourProblemsCommand command)
    {
        var problems = await _repository.GetByGuideIdAsync(command.GuideId);

        var tourIds = problems
            .Select(p => p.TourId)
            .Distinct()
            .ToList();

        var tours = await _tourRepository.GetByIdsAsync(tourIds);
        var tourNames = tours.ToDictionary(t => t.Id, t => t.Name);

        var result = problems
            .Select(p => new GuideTourProblemModel
            {
                Id = p.Id,
                TourId = p.TourId,
                TouristId = p.TouristId,
                Title = p.Title,
                Description = p.Description,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt,
                TourName = tourNames.TryGetValue(p.TourId, out var tourName)
                    ? tourName
                    : "Unknown tour"
            })
            .ToList();

        return GetGuideTourProblemsResult.Ok(result);
    }
}