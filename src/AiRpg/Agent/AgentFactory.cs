namespace AiRpg.Agent;

public static class GameAgentFactory
{
    public static (ChatCompletionAgent Agent, ChatHistoryAgentThread Thread) Create(
        string apiKey,
        string systemPrompt,
        string modelId = "gpt-4o-mini")
    {
        var builder = Kernel.CreateBuilder();
        builder.AddOpenAIChatCompletion(modelId, apiKey);
        var kernel = builder.Build();

        kernel.Plugins.AddFromType<DicePlugin>();

        var agent = new ChatCompletionAgent
        {
            Name = "GameMaster",
            Instructions = systemPrompt,
            Kernel = kernel,
            Arguments = new KernelArguments(
                new OpenAIPromptExecutionSettings
                {
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
                })
        };

        var thread = new ChatHistoryAgentThread();

        return (agent, thread);
    }

    public static string LoadWorldPrompt()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = assembly.GetManifestResourceNames()
            .First(n => n.EndsWith("world.md", StringComparison.OrdinalIgnoreCase));

        using var stream = assembly.GetManifestResourceStream(resourceName)!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    public static string LoadWorldPromptFromFile(string path)
    {
        var fullPath = Path.GetFullPath(path);
        if (!File.Exists(fullPath))
            throw new FileNotFoundException($"World file not found: {fullPath}");

        return File.ReadAllText(fullPath);
    }
}
