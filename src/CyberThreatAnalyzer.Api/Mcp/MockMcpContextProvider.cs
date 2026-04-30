namespace CyberThreatAnalyzer.Api.Mcp;

public sealed class MockMcpContextProvider : IMcpContextProvider
{
    public Task<IReadOnlyDictionary<string, string>> GetContextAsync(string indicator, CancellationToken cancellationToken)
    {
        IReadOnlyDictionary<string, string> context = new Dictionary<string, string>
        {
            ["assetCriticality"] = "high",
            ["tenant"] = "default-org",
            ["observedIndicator"] = indicator,
            ["intelFeedConfidence"] = "medium"
        };

        return Task.FromResult(context);
    }
}
