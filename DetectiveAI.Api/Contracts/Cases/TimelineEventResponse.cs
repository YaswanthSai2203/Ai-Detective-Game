namespace DetectiveAI.Api.Contracts.Cases;

public sealed class TimelineEventResponse
{
    public Guid Id { get; init; }

    public DateTimeOffset OccurredAt { get; init; }

    public string Description { get; init; } = string.Empty;
}
