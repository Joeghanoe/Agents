using System.Text;
using DesignThinkingWorkflow.Application.Interfaces;
using DesignThinkingWorkflow.Domain.Entities;
using DesignThinkingWorkflow.Domain.Interfaces;

namespace DesignThinkingWorkflow.Application.Services
{
    public class DesignThinkingService : IDesignThinkingService
    {
        private readonly IAIAgent _empathyAgent;
        private readonly IUserInteractionService _userInteractionService;
        private readonly IProblemDefinitionService _problemDefinitionService;
        private readonly IIdeationService _ideationService;
        private readonly IEvaluationService _evaluationService;

        public DesignThinkingService(
            Func<string, IAIAgent> agentFactory,
            IUserInteractionService userInteractionService,
            IProblemDefinitionService problemDefinitionService,
            IIdeationService ideationService,
            IEvaluationService evaluationService)
        {
            _empathyAgent = agentFactory("empathy");
            _userInteractionService = userInteractionService;
            _problemDefinitionService = problemDefinitionService;
            _ideationService = ideationService;
            _evaluationService = evaluationService;
        }

        public async Task<ProjectProposal> RunCompleteProcessAsync(string userInterests)
        {
            var context = new StringBuilder();
            context.AppendLine($"=== ORIGINAL USER INPUT ===\n{userInterests}\n");

            // PHASE 1: EMPATHIZE
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 1: EMPATHIZE - Understanding Your Needs");
            Console.WriteLine(new string('=', 60));

            var empathyResult = await _empathyAgent.RunAsync(userInterests);
            context.AppendLine($"=== EMPATHY ANALYSIS ===\n{empathyResult}\n");
            Console.WriteLine(empathyResult);

            // Optional clarifying questions
            var additionalContext = await _userInteractionService.AskClarifyingQuestionsAsync(empathyResult);
            if (!string.IsNullOrEmpty(additionalContext))
            {
                context.AppendLine($"=== ADDITIONAL CONTEXT ===\n{additionalContext}\n");
            }

            // PHASE 2: DEFINE PROBLEM
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 2: DEFINE - Framing the Problem");
            Console.WriteLine(new string('=', 60));

            string problemStatement = await _problemDefinitionService.DefineProblemWithValidationAsync(context.ToString());
            if (string.IsNullOrEmpty(problemStatement))
            {
                Console.WriteLine("\n⚠ Unable to create problem statement.");
                return null!;
            }

            context.AppendLine($"=== VALIDATED PROBLEM STATEMENT ===\n{problemStatement}\n");

            // PHASE 3: IDEATE
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 3: IDEATE - Generating Solutions");
            Console.WriteLine(new string('=', 60));

            var ideas = await _ideationService.GenerateIdeasAsync(context.ToString(), problemStatement);
            if (ideas == null || ideas.Count == 0)
            {
                Console.WriteLine("\n⚠ Failed to generate ideas.");
                return null!;
            }

            // PHASE 4: EVALUATE
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 4: EVALUATE - Assessing & Ranking");
            Console.WriteLine(new string('=', 60));

            var evaluation = await _evaluationService.EvaluateIdeasAsync(context.ToString(), ideas, problemStatement);
            Console.WriteLine(evaluation);

            return new ProjectProposal
            {
                ProblemStatement = problemStatement,
                Ideas = ideas,
                EvaluationSummary = evaluation,
                FullContext = context.ToString()
            };
        }
    }
}
