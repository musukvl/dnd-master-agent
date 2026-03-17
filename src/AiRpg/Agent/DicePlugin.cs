namespace AiRpg.Agent;

public class DicePlugin
{
    [KernelFunction("roll_dice")]
    [Description("Rolls dice using standard DND notation. Returns the individual rolls and total.")]
    public string RollDice(
        [Description("Number of dice to roll (e.g. 1, 2, 3)")] int count = 1,
        [Description("Number of sides on each die (e.g. 4, 6, 8, 10, 12, 20)")] int sides = 20,
        [Description("Modifier to add to the total (e.g. 3 for +3)")] int modifier = 0)
    {
        if (count < 1) count = 1;
        if (sides < 1) sides = 20;

        var rolls = new int[count];
        for (var i = 0; i < count; i++)
            rolls[i] = Random.Shared.Next(1, sides + 1);

        var sum = rolls.Sum() + modifier;
        var modStr = modifier != 0 ? $"+{modifier}" : "";

        return $"🎲 Rolled {count}d{sides}{modStr}: [{string.Join(", ", rolls)}] = {sum}";
    }
}
