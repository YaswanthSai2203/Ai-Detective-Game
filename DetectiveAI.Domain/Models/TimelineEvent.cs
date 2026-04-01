namespace DetectiveAI.Domain.Models;

public sealed class TimelineEvent
{
    public Guid Id { get; init; }

    public DateTimeOffset OccurredAt { get; init; }

    public string Description { get; init; } = string.Empty;
}
