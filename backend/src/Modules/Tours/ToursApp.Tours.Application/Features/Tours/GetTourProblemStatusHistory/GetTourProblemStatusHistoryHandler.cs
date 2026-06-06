using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.GetTourProblemStatusHistory;

public class GetTourProblemStatusHistoryHandler
{
    private readonly ITourProblemRepository _repository;

    public GetTourProblemStatusHistoryHandler(ITourProblemRepository repository)
    {
        _repository = repository;
    }

    public async Task<GetTourProblemStatusHistoryResult> Handle(
        GetTourProblemStatusHistoryCommand command)
    {
        var problem = await _repository.GetByIdAsync(command.ProblemId);

        if (problem == null)
        {
            throw new InvalidOperationException("Tour problem was not found.");
        }

        var events = problem.StatusEvents
            .OrderBy(e => e.CreatedAt)
            .Select(e => new TourProblemStatusHistoryModel
            {
                Id = e.Id,
                TourProblemId = e.TourProblemId,
                OldStatus = e.OldStatus.ToString(),
                NewStatus = e.NewStatus.ToString(),
                CreatedAt = e.CreatedAt
            })
            .ToList();

        return GetTourProblemStatusHistoryResult.Ok(events);
    }
}