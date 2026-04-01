namespace DetectiveAI.Api.Contracts.Cases;

public sealed class GenerateCaseResponse
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Summary { get; init; } = string.Empty;

    public VictimResponse Victim { get; init; } = null!;

    public IReadOnlyList<SuspectResponse> Suspects { get; init; } = Array.Empty<SuspectResponse>();

    public IReadOnlyList<ClueResponse> Clues { get; init; } = Array.Empty<ClueResponse>();

    public IReadOnlyList<TimelineEventResponse> Timeline { get; init; } = Array.Empty<TimelineEventResponse>();
}
