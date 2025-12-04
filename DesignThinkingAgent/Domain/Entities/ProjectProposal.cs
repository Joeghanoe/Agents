namespace DesignThinkingWorkflow.Domain.Entities
{
    public class ProjectProposal
    {
        public string ProblemStatement { get; set; }
        public List<ProjectIdea> Ideas { get; set; } = new();
        public string EvaluationSummary { get; set; }
        public string FullContext { get; set; }
    }
}
