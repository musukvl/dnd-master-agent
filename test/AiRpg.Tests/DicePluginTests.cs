namespace AiRpg.Tests;

public class DicePluginTests
{
    private readonly DicePlugin _plugin = new();

    [Fact]
    public void RollDice_SingleD20_ReturnsBetween1And20()
    {
        for (var i = 0; i < 100; i++)
        {
            var result = _plugin.RollDice(1, 20, 0);
            // Parse the total from "= {total}"
            var total = ParseTotal(result);
            Assert.InRange(total, 1, 20);
        }
    }

    [Fact]
    public void RollDice_WithModifier_AddsModifier()
    {
        // Roll 1d1 (always 1) with modifier +5 => total should be 6
        var result = _plugin.RollDice(1, 1, 5);
        var total = ParseTotal(result);
        Assert.Equal(6, total);
    }

    [Fact]
    public void RollDice_MultipleDice_ReturnsCorrectRange()
    {
        for (var i = 0; i < 100; i++)
        {
            var result = _plugin.RollDice(3, 6, 0);
            var total = ParseTotal(result);
            Assert.InRange(total, 3, 18);
        }
    }

    [Fact]
    public void RollDice_FormatsCorrectly()
    {
        var result = _plugin.RollDice(2, 6, 3);
        Assert.Contains("2d6+3", result);
        Assert.Contains("🎲 Rolled", result);
    }

    [Fact]
    public void RollDice_InvalidCount_DefaultsToOne()
    {
        var result = _plugin.RollDice(0, 20, 0);
        Assert.Contains("1d20", result);
    }

    [Fact]
    public void RollDice_InvalidSides_DefaultsToD20()
    {
        var result = _plugin.RollDice(1, 0, 0);
        Assert.Contains("1d20", result);
    }

    private static int ParseTotal(string result)
    {
        var match = System.Text.RegularExpressions.Regex.Match(result, @"=\s*(\d+)");
        Assert.True(match.Success, $"Could not parse total from: {result}");
        return int.Parse(match.Groups[1].Value);
    }
}
