using DesignThinkingWorkflow.Application.Interfaces;

namespace DesignThinkingWorkflow.Presentation.Console
{
    public class ConsoleApplication
    {
        private readonly IDesignThinkingService _designThinkingService;

        public ConsoleApplication(IDesignThinkingService designThinkingService)
        {
            _designThinkingService = designThinkingService;
        }

        public async Task RunAsync()
        {
            System.Console.WriteLine("==========================================================");
            System.Console.WriteLine("  DESIGN THINKING AI AGENT (CLEAN ARCHITECTURE)");
            System.Console.WriteLine("  Empathize → Define → Ideate → Evaluate");
            System.Console.WriteLine("==========================================================\n");

            System.Console.WriteLine("Enter your interests, goals, or problems:");
            System.Console.Write("Your input: ");
            string? userInput = System.Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                System.Console.WriteLine("No input provided. Exiting.");
                return;
            }

            try
            {
                var proposal = await _designThinkingService.RunCompleteProcessAsync(userInput);

                if (proposal != null)
                {
                    System.Console.WriteLine("\n" + new string('=', 60));
                    System.Console.WriteLine("SUMMARY");
                    System.Console.WriteLine(new string('=', 60));
                    System.Console.WriteLine($"\n✓ Problem Statement Defined");
                    System.Console.WriteLine($"✓ {proposal.Ideas.Count} Ideas Generated");
                    System.Console.WriteLine($"✓ Ideas Evaluated and Ranked");
                }
            }
            catch (Exception ex)
            {
                System.Console.WriteLine($"\n⚠ Error: {ex.Message}");
            }

            System.Console.WriteLine("\nPress any key to exit...");
            System.Console.ReadKey();
        }
    }
}
