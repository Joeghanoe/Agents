using System.Text.Json;
using DesignThinkingWorkflow.Application.Interfaces;
using DesignThinkingWorkflow.Domain.Entities;
using DesignThinkingWorkflow.Domain.Interfaces;

namespace DesignThinkingWorkflow.Application.Services
{
    public class EvaluationService : IEvaluationService
    {
        private readonly IAIAgent _evaluatorAgent;

        public EvaluationService(Func<string, IAIAgent> agentFactory)
        {
            _evaluatorAgent = agentFactory("evaluator");
        }

        public async Task<string> EvaluateIdeasAsync(string context, List<ProjectIdea> ideas, string problemStatement)
        {
            Console.WriteLine("\n[Evaluating and ranking ideas...]");

            var ideasJson = JsonSerializer.Serialize(ideas, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var evaluationInput = $"""
{context}

=== PROBLEM STATEMENT ===
{problemStatement}

=== IDEAS TO EVALUATE ===
{ideasJson}

Evaluate and rank these ideas.
""";

            var evaluationResult = await _evaluatorAgent.RunAsync(evaluationInput);
            return evaluationResult;
        }
    }
}
