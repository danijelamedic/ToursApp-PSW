using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.GetGuideTourProblems;

public class GetGuideTourProblemsHandler
{
    private readonly ITourProblemRepository _repository;

    public GetGuideTourProblemsHandler(ITourProblemRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetGuideTourProblemsResult> Handle(GetGuideTourProblemsCommand command)
    {
        var problems = await _repository.GetByGuideIdAsync(command.GuideId);

        var result = problems
            .Select(p => new GuideTourProblemModel
            {
                Id = p.Id,
                TourId = p.TourId,
                TouristId = p.TouristId,
                Title = p.Title,
                Description = p.Description,
                Status = p.Status.ToString(),
                CreatedAt = p.CreatedAt
            })
            .ToList();

        return GetGuideTourProblemsResult.Ok(result);
    }
}