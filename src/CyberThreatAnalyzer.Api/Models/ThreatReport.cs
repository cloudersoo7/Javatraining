namespace CyberThreatAnalyzer.Api.Models;

public sealed record ThreatReport(
    string Source,
    string Indicator,
    string Description,
    DateTime ObservedAtUtc,
    string Severity);
