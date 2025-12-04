using DesignThinkingWorkflow.Domain.Interfaces;
using Microsoft.Agents.AI;

namespace DesignThinkingWorkflow.Infrastructure.AI
{
    public class AIAgentWrapper : IAIAgent
    {
        private readonly AIAgent _agent;

        public AIAgentWrapper(AIAgent agent)
        {
            _agent = agent;
        }

        public async Task<string> RunAsync(string input)
        {
            var result = await _agent.RunAsync(input);
            return result.Text;
        }
    }
}
