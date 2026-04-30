using CyberThreatAnalyzer.Api.KnowledgeGraph;
using CyberThreatAnalyzer.Api.Mcp;
using CyberThreatAnalyzer.Api.Models;
using CyberThreatAnalyzer.Api.Services;

namespace CyberThreatAnalyzer.Api.Agents;

public sealed class ThreatAgentOrchestrator : IThreatAgentOrchestrator
{
    private readonly IThreatKnowledgeGraph _knowledgeGraph;
    private readonly IMcpContextProvider _mcpContextProvider;
    private readonly ILlmThreatAnalyzer _llmThreatAnalyzer;

    public ThreatAgentOrchestrator(
        IThreatKnowledgeGraph knowledgeGraph,
        IMcpContextProvider mcpContextProvider,
        ILlmThreatAnalyzer llmThreatAnalyzer)
    {
        _knowledgeGraph = knowledgeGraph;
        _mcpContextProvider = mcpContextProvider;
        _llmThreatAnalyzer = llmThreatAnalyzer;
    }

    public async Task<ThreatInsight> AnalyzeAsync(ThreatReport report, CancellationToken cancellationToken)
    {
        await _knowledgeGraph.UpsertAsync(report, cancellationToken);
        var related = await _knowledgeGraph.GetRecentRelatedAsync(report.Indicator, cancellationToken);
        var context = await _mcpContextProvider.GetContextAsync(report.Indicator, cancellationToken);

        return await _llmThreatAnalyzer.AnalyzeAsync(report, related, context, cancellationToken);
    }
}
