using DesignThinkingWorkflow.Domain.Entities;

namespace DesignThinkingWorkflow.Application.Interfaces
{
    public interface IIdeationService
    {
        Task<List<ProjectIdea>> GenerateIdeasAsync(string context, string problemStatement);
    }
}
