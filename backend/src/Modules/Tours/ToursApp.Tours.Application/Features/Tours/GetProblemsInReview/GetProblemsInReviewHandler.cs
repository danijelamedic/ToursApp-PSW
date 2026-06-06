using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.GetProblemsInReview;

public class GetProblemsInReviewHandler
{
    private readonly ITourProblemRepository _repository;

    public GetProblemsInReviewHandler(ITourProblemRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetProblemsInReviewResult> Handle()
    {
        var problems = await _repository.GetInReviewAsync();

        var result = problems
            .Select(p => new ProblemInReviewModel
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

        return GetProblemsInReviewResult.Ok(result);
    }
}