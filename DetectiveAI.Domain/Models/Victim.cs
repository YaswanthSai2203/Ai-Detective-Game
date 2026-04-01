namespace DetectiveAI.Domain.Models;

public sealed class Victim
{
    public Guid Id { get; init; }

    public string Name { get; init; } = string.Empty;

    public int Age { get; init; }

    public string Occupation { get; init; } = string.Empty;

    public string CauseOfDeath { get; init; } = string.Empty;
}
