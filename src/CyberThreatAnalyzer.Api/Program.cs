using CyberThreatAnalyzer.Api.Agents;
using CyberThreatAnalyzer.Api.KnowledgeGraph;
using CyberThreatAnalyzer.Api.Mcp;
using CyberThreatAnalyzer.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<IThreatKnowledgeGraph, InMemoryThreatKnowledgeGraph>();
builder.Services.AddSingleton<IMcpContextProvider, MockMcpContextProvider>();
builder.Services.AddSingleton<ILlmThreatAnalyzer, RuleBasedThreatAnalyzer>();
builder.Services.AddSingleton<IThreatAgentOrchestrator, ThreatAgentOrchestrator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
