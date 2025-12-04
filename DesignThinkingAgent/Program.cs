﻿using DesignThinkingWorkflow.Application.Interfaces;
using DesignThinkingWorkflow.Application.Services;
using DesignThinkingWorkflow.Domain.Interfaces;
using DesignThinkingWorkflow.Infrastructure.AI;
using DesignThinkingWorkflow.Infrastructure.Prompts;
using DesignThinkingWorkflow.Presentation.Console;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DesignThinkingWorkflow
{
    public class Program
    {
        public static async Task Main()
        {
            // Configuration
            var configuration = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddJsonFile("appsettings.Development.json", optional: true, reloadOnChange: true)
                .Build();

            // Dependency Injection Setup
            var services = new ServiceCollection();
            ConfigureServices(services, configuration);
            var serviceProvider = services.BuildServiceProvider();

            // Run Application
            var app = serviceProvider.GetRequiredService<ConsoleApplication>();
            await app.RunAsync();
        }

        private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            // Configuration
            services.AddSingleton(configuration);

            // Infrastructure Layer - Prompts
            services.AddSingleton<IPromptProvider, PromptProvider>();

            // Infrastructure Layer - AI Agent Factory
            var azureEndpoint = configuration["Values:AZURE_OPENAI_URL"] 
                ?? throw new ArgumentNullException("AZURE_OPENAI_URL not set in configuration.");
            var model = configuration["Values:AZURE_OPENAI_MODEL"] 
                ?? throw new ArgumentNullException("AZURE_OPENAI_MODEL not set in configuration.");

            services.AddSingleton(sp =>
            {
                var promptProvider = sp.GetRequiredService<IPromptProvider>();
                return new AzureOpenAIAgentFactory(azureEndpoint, model, promptProvider);
            });

            // Infrastructure Layer - Agent Factory Function
            services.AddSingleton<Func<string, IAIAgent>>(sp =>
            {
                var factory = sp.GetRequiredService<AzureOpenAIAgentFactory>();
                return agentType => factory.CreateAgent(agentType);
            });

            // Application Layer - Services
            services.AddTransient<IDesignThinkingService, DesignThinkingService>();
            services.AddTransient<IProblemDefinitionService, ProblemDefinitionService>();
            services.AddTransient<IIdeationService, IdeationService>();
            services.AddTransient<IEvaluationService, EvaluationService>();

            // Presentation Layer - User Interaction
            services.AddTransient<IUserInteractionService, ConsoleUserInteractionService>();

            // Presentation Layer - Console Application
            services.AddTransient<ConsoleApplication>();
        }
    }
}