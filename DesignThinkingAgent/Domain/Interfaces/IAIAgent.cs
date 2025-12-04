namespace DesignThinkingWorkflow.Domain.Interfaces
{
    public interface IAIAgent
    {
        Task<string> RunAsync(string input);
    }
}
