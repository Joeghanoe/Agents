using System.Text;
using DesignThinkingWorkflow.Application.Interfaces;

namespace DesignThinkingWorkflow.Presentation.Console
{
    public class ConsoleUserInteractionService : IUserInteractionService
    {
        public async Task<string> AskClarifyingQuestionsAsync(string empathyAnalysis)
        {
            if (!empathyAnalysis.Contains("Questions to Explore"))
            {
                return string.Empty;
            }

            System.Console.WriteLine("\n--- I have clarifying questions to better understand your needs ---");
            System.Console.Write("Would you like to answer them? (y/n): ");
            var response = System.Console.ReadLine()?.ToLower();

            if (response != "y" && response != "yes")
            {
                return string.Empty;
            }

            // Simple extraction of questions
            var answers = new StringBuilder();
            var lines = empathyAnalysis.Split('\n');
            int questionNum = 1;

            foreach (var line in lines)
            {
                if (line.TrimStart().StartsWith($"{questionNum}."))
                {
                    System.Console.WriteLine($"\nQ{questionNum}: {line.TrimStart().Substring(2).Trim()}");
                    System.Console.Write("Your answer: ");
                    var answer = System.Console.ReadLine();
                    answers.AppendLine($"Q{questionNum}: {answer}\n");
                    questionNum++;
                }
            }

            return await Task.FromResult(answers.ToString());
        }

        public async Task<string?> HandleProblemValidationAsync(string problemStatement, int attemptNumber, int maxAttempts)
        {
            System.Console.WriteLine("\n--- This is taking a while. Let's make a decision. ---");
            System.Console.WriteLine("Options:");
            System.Console.WriteLine("  1. Accept current problem statement and continue");
            System.Console.WriteLine("  2. Try one more revision");
            System.Console.WriteLine("  3. Manually write your own problem statement");
            System.Console.Write("\nYour choice (1/2/3): ");

            var choice = System.Console.ReadLine()?.Trim();
            
            if (choice == "1")
            {
                System.Console.WriteLine("\n✓ Moving forward with current statement!");
                return await Task.FromResult(problemStatement);
            }
            else if (choice == "3")
            {
                System.Console.WriteLine("\nEnter your problem statement (use 'How might we...' format):");
                var manual = System.Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(manual))
                {
                    return await Task.FromResult(manual);
                }
            }
            
            // choice == "2" or anything else: return null to continue to next attempt
            return null;
        }

        public async Task<bool> ConfirmProceedWithStatementAsync()
        {
            System.Console.Write("Use the last generated problem statement? (y/n): ");
            var finalChoice = System.Console.ReadLine()?.ToLower();
            return await Task.FromResult(finalChoice == "y" || finalChoice == "yes");
        }
    }
}
