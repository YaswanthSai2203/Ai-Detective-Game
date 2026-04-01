namespace DetectiveAI.Domain.Models;

public sealed class Clue
{
    public Guid Id { get; init; }

    public string Description { get; init; } = string.Empty;

    public string Location { get; init; } = string.Empty;

    public bool IsCritical { get; init; }
}
