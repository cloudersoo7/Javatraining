using CyberThreatAnalyzer.Api.Agents;
using CyberThreatAnalyzer.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace CyberThreatAnalyzer.Api.Controllers;

[ApiController]
[Route("api/threat-analysis")]
public sealed class ThreatAnalysisController : ControllerBase
{
    private readonly IThreatAgentOrchestrator _orchestrator;

    public ThreatAnalysisController(IThreatAgentOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<ThreatInsight>> AnalyzeAsync([FromBody] ThreatReport report, CancellationToken cancellationToken)
    {
        var insight = await _orchestrator.AnalyzeAsync(report, cancellationToken);
        return Ok(insight);
    }
}
