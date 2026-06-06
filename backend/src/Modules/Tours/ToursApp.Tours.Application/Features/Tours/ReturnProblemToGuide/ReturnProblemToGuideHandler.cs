using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.ReturnProblemToGuide;

public class ReturnProblemToGuideHandler
{
    private readonly ITourProblemRepository _repository;

    public ReturnProblemToGuideHandler(ITourProblemRepository repository)
    {
        _repository = repository;
    }

    public async Task Handle(ReturnProblemToGuideCommand command)
    {
        var problem = await _repository.GetByIdAsync(command.ProblemId);

        if (problem == null)
        {
            throw new InvalidOperationException("Tour problem was not found.");
        }

        problem.ReturnToGuide();

        await _repository.SaveChangesAsync();
    }
}