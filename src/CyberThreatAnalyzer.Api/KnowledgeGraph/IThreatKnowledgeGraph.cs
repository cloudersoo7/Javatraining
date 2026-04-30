using CyberThreatAnalyzer.Api.Models;

namespace CyberThreatAnalyzer.Api.KnowledgeGraph;

public interface IThreatKnowledgeGraph
{
    Task UpsertAsync(ThreatReport report, CancellationToken cancellationToken);
    Task<IReadOnlyList<ThreatReport>> GetRecentRelatedAsync(string indicator, CancellationToken cancellationToken);
}
