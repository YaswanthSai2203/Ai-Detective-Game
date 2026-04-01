namespace DetectiveAI.Domain.Models;

public sealed class Case
{
    public Guid Id { get; init; }

    public string Title { get; init; } = string.Empty;

    public string Summary { get; init; } = string.Empty;

    public Victim Victim { get; init; } = null!;

    public IReadOnlyList<Suspect> Suspects { get; init; } = Array.Empty<Suspect>();

    public IReadOnlyList<Clue> Clues { get; init; } = Array.Empty<Clue>();

    public IReadOnlyList<TimelineEvent> Timeline { get; init; } = Array.Empty<TimelineEvent>();
}
