using ToursApp.Tours.Core.Domain.Tours.Enums;

namespace ToursApp.Tours.Core.Domain.Tours;

public class Tour
{
    public long Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public TourDifficulty Difficulty { get; private set; }
    public TourCategory Category { get; private set; }
    public decimal Price { get; private set; }
    public DateTime Date { get; private set; }
    public TourStatus Status { get; private set; }
    public long GuideId { get; private set; }

    private readonly List<KeyPoint> _keyPoints = new();
    public IReadOnlyCollection<KeyPoint> KeyPoints => _keyPoints.AsReadOnly();

    private Tour()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    public Tour(
        string name,
        string description,
        TourDifficulty difficulty,
        TourCategory category,
        decimal price,
        DateTime date,
        long guideId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Tour name is required.");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Tour description is required.");

        if (price < 0)
            throw new ArgumentException("Tour price cannot be negative.");

        if (guideId <= 0)
            throw new ArgumentException("Guide id is required.");

        Name = name;
        Description = description;
        Difficulty = difficulty;
        Category = category;
        Price = price;
        Date = date;
        GuideId = guideId;
        Status = TourStatus.Draft;
    }

    public void Publish()
    {
        if (Status != TourStatus.Draft)
            throw new InvalidOperationException("Only draft tours can be published.");

        if (_keyPoints.Count < 2)
            throw new InvalidOperationException("Tour must have at least 2 key points.");

        Status = TourStatus.Published;
    }

    public void RequestReplacement(long guideId)
    {
        if (GuideId != guideId)
            throw new InvalidOperationException("Only the original guide can request replacement.");

        if (Status != TourStatus.Published)
            throw new InvalidOperationException("Only published tours can request replacement.");

        Status = TourStatus.ReplacementRequested;
    }

    public void TakeReplacement(long newGuideId)
    {
        if (newGuideId <= 0)
            throw new ArgumentException("Guide id is required.");

        if (GuideId == newGuideId)
            throw new InvalidOperationException("Original guide cannot take replacement.");

        if (Status != TourStatus.ReplacementRequested)
            throw new InvalidOperationException("Tour is not requesting replacement.");

        GuideId = newGuideId;
        Status = TourStatus.Published;
    }

    public void Cancel()
    {
        if (Status == TourStatus.Cancelled)
            throw new InvalidOperationException("Tour is already cancelled.");

        Status = TourStatus.Cancelled;
    }

    public void AddKeyPoint(KeyPoint keyPoint)
    {
        if (keyPoint == null)
            throw new ArgumentNullException(nameof(keyPoint));

        _keyPoints.Add(keyPoint);
    }
}