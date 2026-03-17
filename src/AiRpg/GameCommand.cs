using AiRpg.Agent;
using AiRpg.Engine;
using AiRpg.UI;

namespace AiRpg;

public sealed class GameSettings : CommandSettings
{
    [CommandOption("--world <PATH>")]
    [Description("Path to a custom world .md file with world setup, character descriptions, and rules. If omitted, the built-in default world is used.")]
    public string? WorldPath { get; set; }
}

public sealed class GameCommand : AsyncCommand<GameSettings>
{
    public override async Task<int> ExecuteAsync(CommandContext context, GameSettings settings, CancellationToken cancellationToken)
    {
        var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY")
            ?? throw new InvalidOperationException("OPENAI_API_KEY environment variable is not set.");;

        var worldPrompt = settings.WorldPath is not null
            ? GameAgentFactory.LoadWorldPromptFromFile(settings.WorldPath)
            : GameAgentFactory.LoadWorldPrompt();

        var (agent, thread) = GameAgentFactory.Create(apiKey, worldPrompt);

        var renderer = new GameRenderer();
        var engine = new GameEngine(agent, thread, renderer);

        await engine.RunAsync(cancellationToken);

        return 0;
    }
}
