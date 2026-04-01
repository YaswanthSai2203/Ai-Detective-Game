namespace DetectiveAI.Api.Contracts.Cases;

public sealed class ClueResponse
{
    public Guid Id { get; init; }

    public string Description { get; init; } = string.Empty;

    public string Location { get; init; } = string.Empty;

    public bool IsCritical { get; init; }
}
