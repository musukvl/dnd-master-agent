using AiRpg;

var app = new CommandApp<GameCommand>();

app.Configure(config =>
{
    config.SetApplicationName("ai-rpg");
    config.AddExample(Array.Empty<string>());
    config.AddExample(["--world", "./my-world.md"]);
});

return await app.RunAsync(args);
