using DetectiveAI.Application.Abstractions;
using DetectiveAI.Domain.Models;

namespace DetectiveAI.Infrastructure.Services;

internal sealed class MockCaseGenerator : ICaseGenerator
{
    public Task<Case> GenerateCaseAsync(CancellationToken cancellationToken = default)
    {
        var generatedCase = new Case
        {
            Id = Guid.NewGuid(),
            Title = "Murder at Harbor Manor",
            Summary = "A famous inventor was found dead in a locked study on the night of a charity gala.",
            Victim = new Victim
            {
                Id = Guid.NewGuid(),
                Name = "Evelyn Hart",
                Age = 47,
                Occupation = "Inventor",
                CauseOfDeath = "Poisoning"
            },
            Suspects =
            [
                new Suspect
                {
                    Id = Guid.NewGuid(),
                    Name = "Adrian Cole",
                    RelationshipToVictim = "Business Partner",
                    Motive = "Dispute over patent ownership",
                    Alibi = "Claims he never left the ballroom"
                },
                new Suspect
                {
                    Id = Guid.NewGuid(),
                    Name = "Mira Voss",
                    RelationshipToVictim = "Former Assistant",
                    Motive = "Recently dismissed under suspicious circumstances",
                    Alibi = "Says she was in the greenhouse during the incident"
                },
                new Suspect
                {
                    Id = Guid.NewGuid(),
                    Name = "Jonah Pike",
                    RelationshipToVictim = "Sibling",
                    Motive = "Conflict over family inheritance",
                    Alibi = "Insists he was making a phone call outside"
                }
            ],
            Clues =
            [
                new Clue
                {
                    Id = Guid.NewGuid(),
                    Description = "A shattered teacup with traces of rare toxin",
                    Location = "Study desk",
                    IsCritical = true
                },
                new Clue
                {
                    Id = Guid.NewGuid(),
                    Description = "A torn glove matching a pair worn by gala staff",
                    Location = "Library hallway",
                    IsCritical = false
                },
                new Clue
                {
                    Id = Guid.NewGuid(),
                    Description = "Security footage gap between 9:12 PM and 9:18 PM",
                    Location = "Control room logs",
                    IsCritical = true
                }
            ],
            Timeline =
            [
                new TimelineEvent
                {
                    Id = Guid.NewGuid(),
                    OccurredAt = new DateTimeOffset(2026, 4, 1, 20, 45, 0, TimeSpan.Zero),
                    Description = "Guests arrive for the Harbor Manor charity gala"
                },
                new TimelineEvent
                {
                    Id = Guid.NewGuid(),
                    OccurredAt = new DateTimeOffset(2026, 4, 1, 21, 5, 0, TimeSpan.Zero),
                    Description = "Victim is seen entering the study with tea"
                },
                new TimelineEvent
                {
                    Id = Guid.NewGuid(),
                    OccurredAt = new DateTimeOffset(2026, 4, 1, 21, 20, 0, TimeSpan.Zero),
                    Description = "A loud crash is heard from the study"
                },
                new TimelineEvent
                {
                    Id = Guid.NewGuid(),
                    OccurredAt = new DateTimeOffset(2026, 4, 1, 21, 28, 0, TimeSpan.Zero),
                    Description = "Victim found deceased; room locked from inside"
                }
            ]
        };

        return Task.FromResult(generatedCase);
    }
}
