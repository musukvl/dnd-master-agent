namespace AiRpg.UI;

public interface IGameRenderer
{
    void RenderTitle();
    void RenderNarrative(string narrative);
    void RenderDiceRoll(string rollResult);
    void RenderSystemMessage(string message);
    string PromptPlayerAction(List<string> options);
    string PromptFreeText(string prompt);
}
