using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.ResolveTourProblems;

public class ResolveTourProblemHandler
{
    private readonly ITourProblemRepository _problemRepository;
    private readonly ITourRepository _tourRepository;

    public ResolveTourProblemHandler(
        ITourProblemRepository problemRepository,
        ITourRepository tourRepository)
    {
        _problemRepository = problemRepository;
        _tourRepository = tourRepository;
    }

    public async Task<ResolveTourProblemResult> Handle(ResolveTourProblemCommand command)
    {
        var problem = await _problemRepository.GetByIdAsync(command.ProblemId);

        if (problem == null)
            throw new InvalidOperationException("Tour problem was not found.");

        var isOwner = await _tourRepository.IsGuideOwnerOfTourAsync(
            command.GuideId,
            problem.TourId);

        if (!isOwner)
            throw new UnauthorizedAccessException("Only the guide of this tour can resolve the problem.");

        problem.Resolve();

        await _problemRepository.SaveChangesAsync();

        return new ResolveTourProblemResult();
    }
}