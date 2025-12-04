using DesignThinkingWorkflow.Application.Interfaces;
using DesignThinkingWorkflow.Domain.Interfaces;

namespace DesignThinkingWorkflow.Application.Services
{
    public class ProblemDefinitionService : IProblemDefinitionService
    {
        private readonly IAIAgent _problemFramerAgent;
        private readonly IAIAgent _critiqueAgent;
        private readonly IUserInteractionService _userInteractionService;

        public ProblemDefinitionService(
            Func<string, IAIAgent> agentFactory,
            IUserInteractionService userInteractionService)
        {
            _problemFramerAgent = agentFactory("problemFramer");
            _critiqueAgent = agentFactory("critique");
            _userInteractionService = userInteractionService;
        }

        public async Task<string> DefineProblemWithValidationAsync(string context)
        {
            const int maxAttempts = 3;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                Console.WriteLine($"\n[Attempt {attempt}/{maxAttempts}] Framing problem statement...");

                var problemResult = await _problemFramerAgent.RunAsync(context);
                Console.WriteLine($"\n{problemResult}");

                // Validate
                Console.WriteLine("\n--- Validating problem statement ---");
                var critiqueResult = await _critiqueAgent.RunAsync(
                    $"{context}\n\n=== PROBLEM STATEMENT TO REVIEW ===\n{problemResult}");
                Console.WriteLine($"\n{critiqueResult}");

                // Parse validation result
                bool isPassed = critiqueResult.Contains("## Assessment") &&
                               critiqueResult.Contains("PASS");

                if (attempt >= 2 && !isPassed)
                {
                    var userDecision = await _userInteractionService.HandleProblemValidationAsync(
                        problemResult, attempt, maxAttempts);
                    
                    if (!string.IsNullOrEmpty(userDecision))
                    {
                        return userDecision;
                    }
                }

                if (isPassed)
                {
                    Console.WriteLine("\n✓ Problem statement validated!");
                    return problemResult;
                }
                else if (attempt < maxAttempts)
                {
                    Console.WriteLine("\n↻ Revising based on critique...");
                    context += $"\n=== PREVIOUS ATTEMPT {attempt} ===\n{problemResult}\n\n=== CRITIQUE ===\n{critiqueResult}\n";
                    context += "\nAddress the ONE main issue mentioned and improve the statement.\n";
                }
            }

            Console.WriteLine("\n⚠ Maximum attempts reached.");
            
            if (await _userInteractionService.ConfirmProceedWithStatementAsync())
            {
                var lastAttempt = await _problemFramerAgent.RunAsync(context);
                return lastAttempt;
            }

            Console.WriteLine("\nEnter your problem statement manually:");
            return Console.ReadLine() ?? string.Empty;
        }
    }
}
