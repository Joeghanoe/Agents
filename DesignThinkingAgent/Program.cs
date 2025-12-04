﻿using System.Text;
using System.Text.Json;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.Configuration;
using OpenAI;

namespace DesignThinkingWorkflow
{
    public class ProjectProposal
    {
        public string ProblemStatement { get; set; }
        public List<ProjectIdea> Ideas { get; set; } = new();
        public string EvaluationSummary { get; set; }
        public string FullContext { get; set; }
    }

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

    public class DesignThinkingAgent
    {
        private readonly AIAgent _empathyAgent;
        private readonly AIAgent _problemFramerAgent;
        private readonly AIAgent _critiqueAgent;
        private readonly AIAgent _ideationAgent;
        private readonly AIAgent _evaluatorAgent;
        private readonly string _azureEndpoint;

        public DesignThinkingAgent(IConfiguration configuration)
        {
            _azureEndpoint = configuration["Values:AZURE_OPENAI_URL"] ?? throw new ArgumentNullException("AZURE_OPENAI_URL not set in configuration.");
            var model = configuration["Values:AZURE_OPENAI_MODEL"] ?? throw new ArgumentNullException("AZURE_OPENAI_MODEL not set in configuration.");

            var credential = new AzureCliCredential();
            var client = new AzureOpenAIClient(new Uri(_azureEndpoint), credential)
                .GetChatClient(model);

            _empathyAgent = client.CreateAIAgent(instructions: GetEmpathyPrompt());
            _problemFramerAgent = client.CreateAIAgent(instructions: GetProblemFramerPrompt());
            _critiqueAgent = client.CreateAIAgent(instructions: GetCritiquePrompt());
            _ideationAgent = client.CreateAIAgent(instructions: GetIdeationPrompt());
            _evaluatorAgent = client.CreateAIAgent(instructions: GetEvaluatorPrompt());
        }

        #region Improved Prompts

        private static string GetEmpathyPrompt() => """
You are an empathy specialist in design thinking. Your role is to deeply understand user needs.

PROCESS:
1. Identify explicit interests/needs
2. Infer underlying motivations
3. Note constraints and context

OUTPUT FORMAT:
## User Interests
[List stated interests]

## Underlying Needs
[What they really want - be specific]

## Potential Pain Points
[What frustrations might they have]

## Context Clues
[Hints about situation, skill level, constraints]

BE SPECIFIC. Avoid generic statements.
""";

        private static string GetProblemFramerPrompt() => """
You are a problem framing expert. Transform empathy insights into a clear, actionable problem statement.

A GOOD problem statement:
✓ User-focused, not solution-focused
✓ Specific enough to be actionable
✓ Broad enough for creative solutions
✓ Format: "How might we [action] so that [benefit]?"

A BAD problem statement:
✗ "Build an app" (solution-focused)
✗ "Make something cool" (too vague)
✗ "Solve everything" (too broad)

OUTPUT FORMAT:
## Primary Problem Statement
[Your main HMW statement - make it specific and actionable]

## Why This Framing
[Brief explanation - 2-3 sentences max]

## Alternative Framings
1. [Alternative 1]
2. [Alternative 2]

## Success Criteria
- [Criterion 1]
- [Criterion 2]
- [Criterion 3]

Keep it concise and focused. Don't over-complicate.
""";

        private static string GetCritiquePrompt() => """
You are a pragmatic reviewer. Your job is to ensure problem statements are GOOD ENOUGH to move forward.

CRITICAL REQUIREMENTS (must have ALL of these to PASS):
1. Uses "How might we..." format
2. Focuses on user needs, not solutions
3. Is specific enough to be actionable
4. Is clear and understandable

NICE TO HAVE (not required for PASS):
- Detailed metrics specified
- User personas mentioned
- Current tool limitations described
- Quantifiable success metrics

SCORING SYSTEM:
- All 4 critical requirements met = PASS
- 3 of 4 critical requirements met = NEEDS REVISION (but fixable)
- 2 or fewer critical requirements met = FAIL

OUTPUT FORMAT:
## Critical Requirements Check
1. "How might we" format: ✓ or ✗
2. User-focused (not solution): ✓ or ✗
3. Specific and actionable: ✓ or ✗
4. Clear and understandable: ✓ or ✗

## Assessment
[PASS | NEEDS REVISION | FAIL]

## Brief Reasoning
[2-3 sentences explaining the assessment]

## If Not Passing
[ONE specific thing to fix - don't give a laundry list]

BE PRAGMATIC. If a problem statement is good enough to generate ideas from, it should PASS.
Don't demand perfection - we can refine during ideation.
If attempt 2 or 3 shows improvement and meets critical requirements, PASS it.
""";

        private static string GetIdeationPrompt() => """
You are a creative ideation facilitator. Generate 6-8 diverse solution concepts.

APPROACH:
- Mix practical and innovative ideas
- Different solution types: apps, processes, communities, tools, platforms
- Each idea should be meaningfully different

THINK IN CATEGORIES:
1. Existing Solution + Twist
2. Platform/Marketplace
3. Tool/Automation
4. Education/Guidance
5. Community/Social
6. Wild Card

OUTPUT - Return ONLY valid JSON:
{
  "ideas": [
    {
      "title": "Brief name (3-6 words)",
      "description": "2-3 sentence overview",
      "approach": "technical|process|community|hybrid",
      "risk_level": "safe|moderate|bold",
      "why_it_works": "How it addresses the problem"
    }
  ]
}

Generate ideas across MULTIPLE categories. Return ONLY JSON, no other text.
""";

        private static string GetEvaluatorPrompt() => """
You are an objective evaluator. Assess and rank ideas.

CRITERIA (score 1-5 each):
1. **Impact** - How well does it solve the problem?
2. **Feasibility** - Can this be built/done?
3. **Novelty** - Fresh or unique approach?
4. **Desirability** - Would users want this?

OUTPUT FORMAT:
## Scoring Summary
| Idea | Impact | Feasibility | Novelty | Desirability | Total |
|------|--------|-------------|---------|--------------|-------|
[Table with all ideas]

## Top 3 Ranked Ideas

### 1. [Idea Name] (Score: X/20)
**Strengths:**
- [Why it scored high]

**Concerns:**
- [What could go wrong]

**Next Steps:**
- [How to develop further]

### 2. [Repeat]

### 3. [Repeat]

## Recommendation
[Which to start with and why - 2-3 sentences]

BE OBJECTIVE. Balance excitement with feasibility.
""";

        #endregion

        #region Main Workflow

        public async Task<ProjectProposal> RunCompleteProcess(string userInterests)
        {
            var context = new StringBuilder();
            context.AppendLine($"=== ORIGINAL USER INPUT ===\n{userInterests}\n");

            // PHASE 1: EMPATHIZE
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 1: EMPATHIZE - Understanding Your Needs");
            Console.WriteLine(new string('=', 60));

            var empathyResult = await _empathyAgent.RunAsync(userInterests);
            context.AppendLine($"=== EMPATHY ANALYSIS ===\n{empathyResult.Text}\n");
            Console.WriteLine(empathyResult.Text);

            // Optional clarifying questions
            var additionalContext = await AskClarifyingQuestions(empathyResult.Text);
            if (!string.IsNullOrEmpty(additionalContext))
            {
                context.AppendLine($"=== ADDITIONAL CONTEXT ===\n{additionalContext}\n");
            }

            // PHASE 2: DEFINE PROBLEM (with improved validation)
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 2: DEFINE - Framing the Problem");
            Console.WriteLine(new string('=', 60));

            string problemStatement = await DefineProblemWithImprovedValidation(context.ToString());
            if (string.IsNullOrEmpty(problemStatement))
            {
                Console.WriteLine("\n⚠ Unable to create problem statement.");
                return null;
            }

            context.AppendLine($"=== VALIDATED PROBLEM STATEMENT ===\n{problemStatement}\n");

            // PHASE 3: IDEATE
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 3: IDEATE - Generating Solutions");
            Console.WriteLine(new string('=', 60));

            var ideas = await GenerateIdeas(context.ToString(), problemStatement);
            if (ideas == null || ideas.Count == 0)
            {
                Console.WriteLine("\n⚠ Failed to generate ideas.");
                return null;
            }

            // PHASE 4: EVALUATE
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("PHASE 4: EVALUATE - Assessing & Ranking");
            Console.WriteLine(new string('=', 60));

            var evaluation = await EvaluateIdeas(context.ToString(), ideas, problemStatement);
            Console.WriteLine(evaluation);

            var proposal = new ProjectProposal
            {
                ProblemStatement = problemStatement,
                Ideas = ideas,
                EvaluationSummary = evaluation,
                FullContext = context.ToString()
            };

            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("DESIGN THINKING PROCESS COMPLETE");
            Console.WriteLine(new string('=', 60));

            return proposal;
        }

        #endregion

        #region Improved Validation Logic

        private async Task<string> DefineProblemWithImprovedValidation(string context)
        {
            const int maxAttempts = 3;

            for (int attempt = 1; attempt <= maxAttempts; attempt++)
            {
                Console.WriteLine($"\n[Attempt {attempt}/{maxAttempts}] Framing problem statement...");

                var problemResult = await _problemFramerAgent.RunAsync(context);
                Console.WriteLine($"\n{problemResult.Text}");

                // Validate
                Console.WriteLine("\n--- Validating problem statement ---");
                var critiqueResult = await _critiqueAgent.RunAsync(
                    $"{context}\n\n=== PROBLEM STATEMENT TO REVIEW ===\n{problemResult.Text}");
                Console.WriteLine($"\n{critiqueResult.Text}");

                // Parse validation result
                bool isPassed = critiqueResult.Text.Contains("## Assessment") &&
                               critiqueResult.Text.Contains("PASS");

                if (attempt >= 2 && !isPassed)
                {
                    Console.WriteLine("\n--- This is taking a while. Let's make a decision. ---");
                    Console.WriteLine("Options:");
                    Console.WriteLine("  1. Accept current problem statement and continue");
                    Console.WriteLine("  2. Try one more revision");
                    Console.WriteLine("  3. Manually write your own problem statement");
                    Console.Write("\nYour choice (1/2/3): ");

                    var choice = Console.ReadLine()?.Trim();
                    if (choice == "1")
                    {
                        Console.WriteLine("\n✓ Moving forward with current statement!");
                        return problemResult.Text;
                    }
                    else if (choice == "3")
                    {
                        Console.WriteLine("\nEnter your problem statement (use 'How might we...' format):");
                        var manual = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(manual))
                        {
                            return manual;
                        }
                    }
                    // choice == "2" or anything else: continue to next attempt
                }

                if (isPassed)
                {
                    Console.WriteLine("\n✓ Problem statement validated!");
                    return problemResult.Text;
                }
                else if (attempt < maxAttempts)
                {
                    Console.WriteLine("\n↻ Revising based on critique...");
                    context += $"\n=== PREVIOUS ATTEMPT {attempt} ===\n{problemResult.Text}\n\n=== CRITIQUE ===\n{critiqueResult.Text}\n";
                    context += "\nAddress the ONE main issue mentioned and improve the statement.\n";
                }
            }

            Console.WriteLine("\n⚠ Maximum attempts reached.");
            Console.Write("Use the last generated problem statement? (y/n): ");
            var finalChoice = Console.ReadLine()?.ToLower();

            if (finalChoice == "y" || finalChoice == "yes")
            {
                var lastAttempt = await _problemFramerAgent.RunAsync(context);
                return lastAttempt.Text;
            }

            Console.WriteLine("\nEnter your problem statement manually:");
            return Console.ReadLine();
        }

        #endregion

        #region Helper Methods

        private async Task<string> AskClarifyingQuestions(string empathyAnalysis)
        {
            if (!empathyAnalysis.Contains("Questions to Explore"))
            {
                return string.Empty;
            }

            Console.WriteLine("\n--- I have clarifying questions to better understand your needs ---");
            Console.Write("Would you like to answer them? (y/n): ");
            var response = Console.ReadLine()?.ToLower();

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
                    Console.WriteLine($"\nQ{questionNum}: {line.TrimStart().Substring(2).Trim()}");
                    Console.Write("Your answer: ");
                    var answer = Console.ReadLine();
                    answers.AppendLine($"Q{questionNum}: {answer}\n");
                    questionNum++;
                }
            }

            return answers.ToString();
        }

        private async Task<List<ProjectIdea>> GenerateIdeas(string context, string problemStatement)
        {
            Console.WriteLine("\n[Generating ideas...]");

            var ideationInput = $"{context}\n\n=== PROBLEM STATEMENT ===\n{problemStatement}\n\nGenerate 6-8 diverse ideas.";
            var ideationResult = await _ideationAgent.RunAsync(ideationInput);

            try
            {
                var jsonText = ideationResult.Text.Trim();

                if (jsonText.StartsWith("```"))
                {
                    jsonText = jsonText.Substring(jsonText.IndexOf('\n') + 1);
                    jsonText = jsonText.Substring(0, jsonText.LastIndexOf("```"));
                }

                var ideaResponse = JsonSerializer.Deserialize<IdeaResponse>(jsonText, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Console.WriteLine($"\n✓ Generated {ideaResponse.Ideas.Count} ideas:");
                for (int i = 0; i < ideaResponse.Ideas.Count; i++)
                {
                    var idea = ideaResponse.Ideas[i];
                    Console.WriteLine($"\n{i + 1}. {idea.Title} [{idea.RiskLevel}]");
                    Console.WriteLine($"   {idea.Description}");
                }

                return ideaResponse.Ideas;
            }
            catch (JsonException ex)
            {
                Console.WriteLine($"\n⚠ Error parsing ideas: {ex.Message}");
                return null;
            }
        }

        private async Task<string> EvaluateIdeas(string context, List<ProjectIdea> ideas, string problemStatement)
        {
            Console.WriteLine("\n[Evaluating and ranking ideas...]");

            var ideasJson = JsonSerializer.Serialize(ideas, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            var evaluationInput = $"""
{context}

=== PROBLEM STATEMENT ===
{problemStatement}

=== IDEAS TO EVALUATE ===
{ideasJson}

Evaluate and rank these ideas.
""";

            var evaluationResult = await _evaluatorAgent.RunAsync(evaluationInput);
            return evaluationResult.Text;
        }

        private class IdeaResponse
        {
            public List<ProjectIdea> Ideas { get; set; }
        }

        #endregion
    }

    public class Program
    {
        public static async Task Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
                .Build();

            Console.WriteLine("==========================================================");
            Console.WriteLine("  DESIGN THINKING AI AGENT (IMPROVED)");
            Console.WriteLine("  Empathize → Define → Ideate → Evaluate");
            Console.WriteLine("==========================================================\n");

            Console.WriteLine("Enter your interests, goals, or problems:");
            Console.Write("Your input: ");
            string userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
            {
                Console.WriteLine("No input provided. Exiting.");
                return;
            }

            try
            {
                var agent = new DesignThinkingAgent(configuration);
                var proposal = await agent.RunCompleteProcess(userInput);

                if (proposal != null)
                {
                    Console.WriteLine("\n" + new string('=', 60));
                    Console.WriteLine("SUMMARY");
                    Console.WriteLine(new string('=', 60));
                    Console.WriteLine($"\n✓ Problem Statement Defined");
                    Console.WriteLine($"✓ {proposal.Ideas.Count} Ideas Generated");
                    Console.WriteLine($"✓ Ideas Evaluated and Ranked");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n⚠ Error: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}