namespace DesignThinkingWorkflow.Application.Interfaces
{
    public interface IUserInteractionService
    {
        Task<string> AskClarifyingQuestionsAsync(string empathyAnalysis);
        Task<string?> HandleProblemValidationAsync(string problemStatement, int attemptNumber, int maxAttempts);
        Task<bool> ConfirmProceedWithStatementAsync();
    }
}
