using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Core.Domain.Tours;

public class TourProblem
{
    public long Id { get; private set; }
    public long TourId { get; private set; }
    public long TouristId { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public TourProblemStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public List<TourProblemStatusEvent> StatusEvents { get; private set; }

    private TourProblem()
    {
        Title = string.Empty;
        Description = string.Empty;
        StatusEvents = new List<TourProblemStatusEvent>();
    }

    public TourProblem(long tourId, long touristId, string title, string description)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Problem title is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Problem description is required.");

        TourId = tourId;
        TouristId = touristId;
        Title = title.Trim();
        Description = description.Trim();
        Status = TourProblemStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        StatusEvents = new List<TourProblemStatusEvent>();

        AddStatusEvent(Status, Status);
    }

    public void Resolve()
    {
        if (Status != TourProblemStatus.Pending)
            throw new InvalidOperationException(
                "Only pending problems can be resolved.");

        ChangeStatus(TourProblemStatus.Resolved);
    }

    public void SendToReview()
    {
        if (Status != TourProblemStatus.Pending)
            throw new InvalidOperationException(
                "Only pending problems can be sent to review.");

        ChangeStatus(TourProblemStatus.InReview);
    }

    public void ReturnToPending()
    {
        ChangeStatus(TourProblemStatus.Pending);
    }

    public void Reject()
    {
        if (Status != TourProblemStatus.InReview)
        {
            throw new InvalidOperationException(
                "Only problems in review can be rejected.");
        }

        var oldStatus = Status;

        Status = TourProblemStatus.Rejected;

        AddStatusEvent(oldStatus, Status);
    }

    private void ChangeStatus(TourProblemStatus newStatus)
    {
        var oldStatus = Status;

        Status = newStatus;
        AddStatusEvent(oldStatus, newStatus);
    }

    private void AddStatusEvent(TourProblemStatus oldStatus, TourProblemStatus newStatus)
    {
        StatusEvents.Add(new TourProblemStatusEvent(oldStatus, newStatus));
    }

    public void ReturnToGuide()
    {
        if (Status != TourProblemStatus.InReview)
        {
            throw new InvalidOperationException(
                "Only problems in review can be returned to guide.");
        }

        var oldStatus = Status;

        Status = TourProblemStatus.Pending;

        AddStatusEvent(oldStatus, Status);
    }
}