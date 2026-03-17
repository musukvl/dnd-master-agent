namespace AiRpg.Tests;

public class GameEngineTests
{
    [Fact]
    public void ParseResponse_StandardFormat_ReturnsFiveActions()
    {
        var response = """
            You enter the dimly lit tavern. The smell of roasted meat fills the air.
            A grizzled dwarf sits in the corner, eyeing you suspiciously.

            1. Approach the dwarf and introduce yourself
            2. Head to the bar and order a drink
            3. Check the notice board on the wall
            4. Find a quiet corner and observe the room
            5. Ask the barkeep about recent rumors
            """;

        var (narrative, actions) = GameEngine.ParseResponse(response);

        Assert.Equal(5, actions.Count);
        Assert.Contains("Approach the dwarf", actions[0]);
        Assert.Contains("Head to the bar", actions[1]);
        Assert.Contains("tavern", narrative);
    }

    [Fact]
    public void ParseResponse_MalformedResponse_ReturnsEmptyActions()
    {
        var response = "The dragon breathes fire. You dodge to the left. What do you do next?";

        var (narrative, actions) = GameEngine.ParseResponse(response);

        Assert.Empty(actions);
        Assert.Equal(response, narrative);
    }

    [Fact]
    public void ParseResponse_EmptyResponse_ReturnsEmptyResult()
    {
        var (narrative, actions) = GameEngine.ParseResponse("");

        Assert.Empty(narrative);
        Assert.Empty(actions);
    }

    [Fact]
    public void ParseResponse_NullResponse_ReturnsEmptyResult()
    {
        var (narrative, actions) = GameEngine.ParseResponse(null!);

        Assert.Empty(narrative);
        Assert.Empty(actions);
    }

    [Fact]
    public void ParseResponse_NarrativeBeforeActions_SplitsCorrectly()
    {
        var response = """
            The ancient door creaks open, revealing a dark chamber beyond.
            Cobwebs hang from the ceiling and the air smells of dust and decay.

            1. Enter the chamber cautiously with your torch raised
            2. Cast a light spell to illuminate the room
            3. Listen carefully for any sounds from within
            4. Search the doorframe for traps before proceeding
            5. Call out to see if anyone is inside
            """;

        var (narrative, actions) = GameEngine.ParseResponse(response);

        Assert.Contains("ancient door", narrative);
        Assert.DoesNotContain("1.", narrative);
        Assert.Equal(5, actions.Count);
        Assert.Equal("Enter the chamber cautiously with your torch raised", actions[0]);
    }

    [Fact]
    public void ParseResponse_PartialActions_ReturnsWhatItFinds()
    {
        var response = """
            You see a fork in the road.

            1. Go left
            2. Go right
            """;

        var (narrative, actions) = GameEngine.ParseResponse(response);

        Assert.Equal(2, actions.Count);
        Assert.Contains("fork in the road", narrative);
    }
}
