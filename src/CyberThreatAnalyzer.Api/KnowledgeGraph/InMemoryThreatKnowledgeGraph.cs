using CyberThreatAnalyzer.Api.Models;

namespace CyberThreatAnalyzer.Api.KnowledgeGraph;

public sealed class InMemoryThreatKnowledgeGraph : IThreatKnowledgeGraph
{
    private readonly List<ThreatReport> _reports = [];

    public Task UpsertAsync(ThreatReport report, CancellationToken cancellationToken)
    {
        _reports.Add(report);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<ThreatReport>> GetRecentRelatedAsync(string indicator, CancellationToken cancellationToken)
    {
        IReadOnlyList<ThreatReport> related = _reports
            .Where(r => r.Indicator.Contains(indicator, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(r => r.ObservedAtUtc)
            .Take(5)
            .ToList();

        return Task.FromResult(related);
    }
}
