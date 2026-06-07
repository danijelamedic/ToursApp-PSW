using ToursApp.Tours.Application.Interfaces;

namespace ToursApp.Tours.Application.Features.Tours.SendTourProblemToReview;

public class SendTourProblemToReviewHandler
{
    private readonly ITourProblemRepository _problemRepository;
    private readonly ITourRepository _tourRepository;

    public SendTourProblemToReviewHandler(
        ITourProblemRepository problemRepository,
        ITourRepository tourRepository)
    {
        _problemRepository = problemRepository;
        _tourRepository = tourRepository;
    }

    public async Task<SendTourProblemToReviewResult> Handle(SendTourProblemToReviewCommand command)
    {
        var problem = await _problemRepository.GetByIdAsync(command.ProblemId);

        if (problem == null)
            throw new InvalidOperationException("Tour problem was not found.");

        var isOwner = await _tourRepository.IsGuideOwnerOfTourAsync(
            command.GuideId,
            problem.TourId);

        if (!isOwner)
            throw new UnauthorizedAccessException("Only the guide of this tour can send the problem to review.");

        problem.SendToReview();

        await _problemRepository.SaveChangesAsync();

        return new SendTourProblemToReviewResult();
    }
}