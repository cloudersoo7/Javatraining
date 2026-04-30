using CyberThreatAnalyzer.Api.Models;

namespace CyberThreatAnalyzer.Api.Services;

public interface ILlmThreatAnalyzer
{
    Task<ThreatInsight> AnalyzeAsync(
        ThreatReport report,
        IReadOnlyList<ThreatReport> related,
        IReadOnlyDictionary<string, string> context,
        CancellationToken cancellationToken);
}
