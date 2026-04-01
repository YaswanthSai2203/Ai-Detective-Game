using DetectiveAI.Domain.Models;

namespace DetectiveAI.Application.Abstractions;

public interface ICaseGenerator
{
    Task<Case> GenerateCaseAsync(CancellationToken cancellationToken = default);
}
