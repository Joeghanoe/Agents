using DesignThinkingWorkflow.Domain.Entities;

namespace DesignThinkingWorkflow.Application.Interfaces
{
    public interface IDesignThinkingService
    {
        Task<ProjectProposal> RunCompleteProcessAsync(string userInterests);
    }
}
