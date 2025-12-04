using System.Text.Json;
using DesignThinkingWorkflow.Application.Interfaces;
using DesignThinkingWorkflow.Domain.Entities;
using DesignThinkingWorkflow.Domain.Interfaces;

namespace DesignThinkingWorkflow.Application.Services
{
    public class IdeationService : IIdeationService
    {
        private readonly IAIAgent _ideationAgent;

        public IdeationService(Func<string, IAIAgent> agentFactory)
        {
            _ideationAgent = agentFactory("ideation");
        }

        public async Task<List<ProjectIdea>> GenerateIdeasAsync(string context, string problemStatement)
        {
            Console.WriteLine("\n[Generating ideas...]");

            var ideationInput = $"{context}\n\n=== PROBLEM STATEMENT ===\n{problemStatement}\n\nGenerate 6-8 diverse ideas.";
            var ideationResult = await _ideationAgent.RunAsync(ideationInput);

            try
            {
                var jsonText = ideationResult.Trim();

                if (jsonText.StartsWith("```"))
                {
                    jsonText = jsonText.Substring(jsonText.IndexOf('\n') + 1);
                    jsonText = jsonText.Substring(0, jsonText.LastIndexOf("```"));
                }

                var ideaResponse = JsonSerializer.Deserialize<IdeaResponse>(jsonText, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (ideaResponse?.Ideas == null)
                {
                    Console.WriteLine("\n⚠ Failed to parse ideas response.");
                    return null!;
                }

                Console.WriteLine($"\n✓ Generated {ideaResponse.Ideas.Count} ideas:");
                for (int i = 0; i < ideaResponse.Ideas.Count; i++)
                {
                    var idea = ideaResponse.Ideas[i];
                    Console.WriteLine($"\n{i + 1}. {idea.Title} [{idea.RiskLevel}]");
                    Console.WriteLine($"   {idea.Description}");
                }

                return ideaResponse.Ideas;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"\n⚠ Error parsing ideas: {ex.Message}");
                return null!;
            }
        }

        private class IdeaResponse
        {
            public List<ProjectIdea> Ideas { get; set; } = new();
        }
    }
}
