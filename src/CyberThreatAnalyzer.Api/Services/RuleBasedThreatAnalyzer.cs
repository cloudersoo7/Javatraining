using CyberThreatAnalyzer.Api.Models;

namespace CyberThreatAnalyzer.Api.Services;

public sealed class RuleBasedThreatAnalyzer : ILlmThreatAnalyzer
{
    public Task<ThreatInsight> AnalyzeAsync(
        ThreatReport report,
        IReadOnlyList<ThreatReport> related,
        IReadOnlyDictionary<string, string> context,
        CancellationToken cancellationToken)
    {
        var risk = report.Severity.Equals("critical", StringComparison.OrdinalIgnoreCase)
            ? "Critical"
            : related.Count >= 3
                ? "High"
                : "Moderate";

        var tactics = new List<string> { "Initial Access", "Execution" };
        if (report.Description.Contains("lateral", StringComparison.OrdinalIgnoreCase))
        {
            tactics.Add("Lateral Movement");
        }

        var actions = new List<string>
        {
            "Isolate affected host",
            "Block IOC in EDR and firewall",
            "Hunt for related indicators across logs"
        };

        var summary = $"Indicator '{report.Indicator}' observed from {report.Source}. " +
                      $"{related.Count} related events found in knowledge graph.";

        return Task.FromResult(new ThreatInsight(summary, risk, tactics, actions, context));
    }
}
