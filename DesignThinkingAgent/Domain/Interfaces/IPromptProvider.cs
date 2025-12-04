namespace DesignThinkingWorkflow.Domain.Interfaces
{
    public interface IPromptProvider
    {
        string GetEmpathyPrompt();
        string GetProblemFramerPrompt();
        string GetCritiquePrompt();
        string GetIdeationPrompt();
        string GetEvaluatorPrompt();
    }
}
