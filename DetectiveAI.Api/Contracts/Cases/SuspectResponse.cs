namespace DetectiveAI.Api.Contracts.Cases;

public sealed class SuspectResponse
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public string RelationshipToVictim { get; init; } = string.Empty;

    public string Motive { get; init; } = string.Empty;

    public string Alibi { get; init; } = string.Empty;
}
