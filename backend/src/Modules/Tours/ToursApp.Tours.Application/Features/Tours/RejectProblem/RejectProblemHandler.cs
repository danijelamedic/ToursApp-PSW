using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.RejectProblem;

public class RejectProblemHandler
{
    private readonly ITourProblemRepository _repository;

    public RejectProblemHandler(ITourProblemRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(RejectProblemCommand command)
    {
        var problem = await _repository.GetByIdAsync(command.ProblemId);

        if (problem == null)
        {
            throw new InvalidOperationException("Tour problem was not found.");
        }

        problem.Reject();

        await _repository.SaveChangesAsync();
    }
}