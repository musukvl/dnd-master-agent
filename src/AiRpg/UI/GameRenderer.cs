namespace AiRpg.UI;

public class GameRenderer : IGameRenderer
{
    public void RenderTitle()
    {
        AnsiConsole.Clear();
        var title = new FigletText("AI  RPG")
            .Centered()
            .Color(Color.Gold1);
        AnsiConsole.Write(title);

        var subtitle = new Rule("[yellow]A Dungeons & Dragons Solo Adventure powered by Semantic Kernel[/]")
            .RuleStyle("grey");
        AnsiConsole.Write(subtitle);
        AnsiConsole.WriteLine();
    }

    public void RenderNarrative(string narrative)
    {
        var panel = new Panel(Markup.Escape(narrative))
        {
            Header = new PanelHeader("[bold yellow] Game Master [/]"),
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Yellow),
            Padding = new Padding(2, 1)
        };
        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
    }

    public void RenderDiceRoll(string rollResult)
    {
        var panel = new Panel($"[bold cyan]{Markup.Escape(rollResult)}[/]")
        {
            Header = new PanelHeader("[bold cyan] Dice Roll [/]"),
            Border = BoxBorder.Heavy,
            BorderStyle = new Style(Color.Cyan1),
            Padding = new Padding(1, 0)
        };
        AnsiConsole.Write(panel);
        AnsiConsole.WriteLine();
    }

    public void RenderSystemMessage(string message)
    {
        AnsiConsole.MarkupLine($"[grey]{Markup.Escape(message)}[/]");
        AnsiConsole.WriteLine();
    }

    public string PromptPlayerAction(List<string> options)
    {
        var choices = new List<string>(options) { "[dim]Other (type your own)[/]", "[red]Quit[/]" };

        var selection = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[bold green]What do you do?[/]")
                .PageSize(10)
                .HighlightStyle(new Style(Color.Green))
                .AddChoices(choices));

        if (selection.Contains("Other"))
            return PromptFreeText("Describe your action");

        if (selection.Contains("Quit"))
            return "quit";

        return selection;
    }

    public string PromptFreeText(string prompt)
    {
        return AnsiConsole.Prompt(
            new TextPrompt<string>($"[bold green]{Markup.Escape(prompt)}:[/]")
                .PromptStyle("white"));
    }
}
