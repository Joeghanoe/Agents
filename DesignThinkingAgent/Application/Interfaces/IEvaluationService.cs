using DesignThinkingWorkflow.Domain.Entities;

namespace DesignThinkingWorkflow.Application.Interfaces
{
    public interface IEvaluationService
    {
        Task<string> EvaluateIdeasAsync(string context, List<ProjectIdea> ideas, string problemStatement);
    }
}
