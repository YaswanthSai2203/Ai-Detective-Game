using DetectiveAI.Api.Contracts.Cases;
using DetectiveAI.Api.Mappings;
using DetectiveAI.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace DetectiveAI.Api.Controllers;

[ApiController]
[Route("cases")]
public sealed class CasesController(ICaseGenerator caseGenerator) : ControllerBase
{
    [HttpPost("generate")]
    [ProducesResponseType(typeof(GenerateCaseResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<GenerateCaseResponse>> GenerateCase(CancellationToken cancellationToken)
    {
        var generatedCase = await caseGenerator.GenerateCaseAsync(cancellationToken);
        var response = generatedCase.ToResponse();

        return Ok(response);
    }
}
