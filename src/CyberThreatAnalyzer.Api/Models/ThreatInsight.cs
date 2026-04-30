namespace CyberThreatAnalyzer.Api.Models;

public sealed record ThreatInsight(
    string Summary,
    string RiskLevel,
    IReadOnlyList<string> Tactics,
    IReadOnlyList<string> RecommendedActions,
    IReadOnlyDictionary<string, string> Context);
