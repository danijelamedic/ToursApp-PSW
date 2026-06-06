using ToursApp.Tours.Application.Interfaces;
using ToursApp.Tours.Core.Domain.Tours;

namespace ToursApp.Tours.Application.Features.ReportTourProblems;

public class CreateTourProblemHandler
{
    private readonly ITourProblemRepository _repository;
    private readonly IPurchaseChecker _purchaseChecker;

    public CreateTourProblemHandler(
        ITourProblemRepository repository,
        IPurchaseChecker purchaseValidator)
    {
        _repository = repository;
        _purchaseChecker = purchaseValidator;
    }

    public async Task Handle(CreateTourProblemCommand command)
    {
        var hasPurchased = await _purchaseChecker.HasPurchasedTourAsync(
            command.TouristId,
            command.TourId);

        if (!hasPurchased)
            throw new InvalidOperationException("Tourist can report problems only for purchased tours.");

        var problem = new TourProblem(
            command.TourId,
            command.TouristId,
            command.Title,
            command.Description);

        await _repository.AddAsync(problem);
    }
}