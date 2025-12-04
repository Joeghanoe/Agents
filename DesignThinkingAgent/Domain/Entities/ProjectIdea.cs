namespace DesignThinkingWorkflow.Domain.Entities
{
    public class ProjectIdea
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Approach { get; set; }
        public string RiskLevel { get; set; }
        public string WhyItWorks { get; set; }
        public int Score { get; set; }
        public string Strengths { get; set; }
        public string Concerns { get; set; }
    }
}
