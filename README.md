# Cyber Threat Analyzer (.NET)

This starter project provides a C#/.NET Web API skeleton for cyber threat analysis using:

- **LLM analysis abstraction** (`ILlmThreatAnalyzer`)
- **MCP context provider abstraction** (`IMcpContextProvider`)
- **Agentic orchestration layer** (`IThreatAgentOrchestrator`)
- **Knowledge graph access layer** (`IThreatKnowledgeGraph`)

## Architecture

1. `ThreatAnalysisController` accepts threat reports.
2. `ThreatAgentOrchestrator` coordinates the flow.
3. Data is persisted/retrieved from a knowledge graph adapter.
4. MCP context is fetched for enrichment.
5. LLM analyzer returns final threat insights.

## Next steps

- Replace `RuleBasedThreatAnalyzer` with a real LLM implementation (Azure OpenAI / OpenAI API).
- Replace `MockMcpContextProvider` with a real MCP client to fetch SIEM/asset context.
- Replace `InMemoryThreatKnowledgeGraph` with Neo4j, Cosmos DB Gremlin, or RDF store.
- Add authentication/authorization and SOC-specific audit logging.
