namespace AiRpg.Engine;

using AiRpg.UI;
using Microsoft.SemanticKernel;

public class GameEngine : IGameEngine
{
    private readonly ChatCompletionAgent _agent;
    private readonly AgentThread _thread;
    private readonly IGameRenderer _renderer;

    private static readonly Regex ActionPattern = new(@"^\s*\d+\.\s+(.+)$", RegexOptions.Multiline);

    public GameEngine(ChatCompletionAgent agent, AgentThread thread, IGameRenderer renderer)
    {
        _agent = agent;
        _thread = thread;
        _renderer = renderer;
    }

    public async Task RunAsync(CancellationToken cancellationToken = default)
    {
        _renderer.RenderTitle();

        var characterIntro = _renderer.PromptFreeText("Enter your character's name and class (e.g. 'Thorin, Dwarf Fighter')");

        _renderer.RenderSystemMessage("The adventure begins...");

        var response = await SendMessageAsync(characterIntro, cancellationToken);
        HandleResponse(response);

        while (true)
        {
            var (narrative, actions) = ParseResponse(response);

            _renderer.RenderNarrative(narrative);

            if (actions.Count == 0)
            {
                // AI didn't follow format — let player type freely
                var freeInput = _renderer.PromptFreeText("What do you do?");
                if (IsQuit(freeInput)) break;
                response = await SendMessageAsync(freeInput, cancellationToken);
            }
            else
            {
                var choice = _renderer.PromptPlayerAction(actions);
                if (IsQuit(choice)) break;
                response = await SendMessageAsync(choice, cancellationToken);
            }
        }

        _renderer.RenderSystemMessage("Thanks for playing! May your dice always roll high.");
    }

    private async Task<string> SendMessageAsync(string userMessage, CancellationToken ct)
    {
        var sb = new StringBuilder();
        var messages = new List<ChatMessageContent>
        {
            new(AuthorRole.User, userMessage)
        };

        await foreach (var response in _agent.InvokeAsync(messages, _thread, cancellationToken: ct))
        {
            if (response.Message.Content is not null)
                sb.Append(response.Message.Content);
        }

        return sb.ToString();
    }

    private void HandleResponse(string response)
    {
        // Detect and render any dice roll results embedded in the response
        var diceMatches = Regex.Matches(response, @"🎲[^\n]+");
        foreach (Match match in diceMatches)
            _renderer.RenderDiceRoll(match.Value);
    }

    public static (string Narrative, List<string> Actions) ParseResponse(string response)
    {
        if (string.IsNullOrWhiteSpace(response))
            return ("", []);

        var matches = ActionPattern.Matches(response);
        if (matches.Count == 0)
            return (response.Trim(), []);

        var firstMatchIndex = matches[0].Index;
        var narrative = response[..firstMatchIndex].Trim();
        var actions = matches.Select(m => m.Groups[1].Value.Trim()).ToList();

        return (narrative, actions);
    }

    private static bool IsQuit(string input) =>
        string.Equals(input, "quit", StringComparison.OrdinalIgnoreCase);
}
