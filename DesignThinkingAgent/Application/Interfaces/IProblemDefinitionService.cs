namespace DesignThinkingWorkflow.Application.Interfaces
{
    public interface IProblemDefinitionService
    {
        Task<string> DefineProblemWithValidationAsync(string context);
    }
}
