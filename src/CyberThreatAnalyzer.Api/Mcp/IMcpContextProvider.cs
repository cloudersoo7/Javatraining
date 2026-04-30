namespace CyberThreatAnalyzer.Api.Mcp;

public interface IMcpContextProvider
{
    Task<IReadOnlyDictionary<string, string>> GetContextAsync(string indicator, CancellationToken cancellationToken);
}
