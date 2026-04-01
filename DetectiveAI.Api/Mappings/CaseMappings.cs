using DetectiveAI.Api.Contracts.Cases;
using DetectiveAI.Domain.Models;

namespace DetectiveAI.Api.Mappings;

internal static class CaseMappings
{
    public static GenerateCaseResponse ToResponse(this Case source)
    {
        return new GenerateCaseResponse
        {
            Id = source.Id,
            Title = source.Title,
            Summary = source.Summary,
            Victim = new VictimResponse
            {
                Id = source.Victim.Id,
                Name = source.Victim.Name,
                Age = source.Victim.Age,
                Occupation = source.Victim.Occupation,
                CauseOfDeath = source.Victim.CauseOfDeath
            },
            Suspects = source.Suspects
                .Select(suspect => new SuspectResponse
                {
                    Id = suspect.Id,
                    Name = suspect.Name,
                    RelationshipToVictim = suspect.RelationshipToVictim,
                    Motive = suspect.Motive,
                    Alibi = suspect.Alibi
                })
                .ToList(),
            Clues = source.Clues
                .Select(clue => new ClueResponse
                {
                    Id = clue.Id,
                    Description = clue.Description,
                    Location = clue.Location,
                    IsCritical = clue.IsCritical
                })
                .ToList(),
            Timeline = source.Timeline
                .Select(timelineEvent => new TimelineEventResponse
                {
                    Id = timelineEvent.Id,
                    OccurredAt = timelineEvent.OccurredAt,
                    Description = timelineEvent.Description
                })
                .ToList()
        };
    }
}
