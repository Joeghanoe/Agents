using Azure.AI.OpenAI;
using Azure.Identity;
using DesignThinkingWorkflow.Domain.Interfaces;
using Microsoft.Agents.AI;
using OpenAI;
using OpenAI.Chat;

namespace DesignThinkingWorkflow.Infrastructure.AI
{
    public class AzureOpenAIAgentFactory
    {
        private readonly ChatClient _chatClient;
        private readonly IPromptProvider _promptProvider;

        public AzureOpenAIAgentFactory(string azureEndpoint, string model, IPromptProvider promptProvider)
        {
            var credential = new AzureCliCredential();
            _chatClient = new AzureOpenAIClient(new Uri(azureEndpoint), credential)
                .GetChatClient(model);
            _promptProvider = promptProvider;
        }

        public IAIAgent CreateAgent(string agentType)
        {
            var instructions = agentType.ToLower() switch
            {
                "empathy" => _promptProvider.GetEmpathyPrompt(),
                "problemframer" => _promptProvider.GetProblemFramerPrompt(),
                "critique" => _promptProvider.GetCritiquePrompt(),
                "ideation" => _promptProvider.GetIdeationPrompt(),
                "evaluator" => _promptProvider.GetEvaluatorPrompt(),
                _ => throw new ArgumentException($"Unknown agent type: {agentType}")
            };

            var aiAgent = _chatClient.CreateAIAgent(instructions: instructions);
            return new AIAgentWrapper(aiAgent);
        }
    }
}
