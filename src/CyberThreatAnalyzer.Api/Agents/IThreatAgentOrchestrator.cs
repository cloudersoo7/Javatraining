using CyberThreatAnalyzer.Api.Models;

namespace CyberThreatAnalyzer.Api.Agents;

public interface IThreatAgentOrchestrator
{
    Task<ThreatInsight> AnalyzeAsync(ThreatReport report, CancellationToken cancellationToken);
}
