using Xunit;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;
using Doelloos.Domain.Games.X01;


namespace Doelloos.Domain.Tests.Games.X01;

public class X01RulesTests
{
    [Fact]
    public void ApplyDart_On501Triple20_LeavesScore441()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: false));
        var state = new X01State([501]);

        var result = rules.ApplyDart(state, 0, Dart.Triple(20));

        Assert.Equal(DartOutcome.Continue, result.Outcome);
        Assert.Equal(441, result.State.RemainingScores[0]);
    }

    [Fact]
    public void ApplyDart_On10Single20_IsBust()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: false));
        var state = new X01State([10]);

        var result = rules.ApplyDart(state, 0, Dart.Single(20));

        Assert.Equal(DartOutcome.Bust, result.Outcome);
    }

    [Fact]
    public void ApplyDart_On40Double20_IsWin()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: true));
        var state = new X01State([40]);

        var result = rules.ApplyDart(state, 0, Dart.Double(20));

        Assert.Equal(DartOutcome.Win, result.Outcome);
        Assert.Equal(new[] { 0 }, result.Winners);
    }

    [Fact]
    public void ApplyDart_DoubleOutOn21Single20_IsBust()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: true));
        var state = new X01State([21]);

        var result = rules.ApplyDart(state, 0, Dart.Single(20));

        Assert.Equal(DartOutcome.Bust, result.Outcome);
    }

    [Fact]
    public void ApplyDart_NoDoubleOutOn21Single20_LeavesOne()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: false));
        var state = new X01State([21]);

        var result = rules.ApplyDart(state, 0, Dart.Single(20));

        Assert.Equal(DartOutcome.Continue, result.Outcome);
        Assert.Equal(1, result.State.RemainingScores[0]);
    }

    [Fact]
    public void ApplyDart_On60Triple20_IsWin()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: false));
        var state = new X01State([60]);

        var result = rules.ApplyDart(state, 0, Dart.Triple(20));

        Assert.Equal(DartOutcome.Win, result.Outcome);
        Assert.Equal(new[] { 0 }, result.Winners);
    }

    [Fact]
    public void ApplyDart_DoubleOutOn20Single20_IsBust()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: true));
        var state = new X01State([20]);

        var result = rules.ApplyDart(state, 0, Dart.Single(20));

        Assert.Equal(DartOutcome.Bust, result.Outcome);
        Assert.Equal(20, result.State.RemainingScores[0]);
    }

    [Fact]
    public void ApplyDart_DoubleOutOn50InnerBull_IsWin()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: true));
        var state = new X01State([50]);

        var result = rules.ApplyDart(state, 0, Dart.InnerBull);

        Assert.Equal(DartOutcome.Win, result.Outcome);
        Assert.Equal(new[] { 0 }, result.Winners);
    }

    [Fact]
    public void Start_ThreePlayers_AllStartOn301()
    {
        var rules = new X01Rules(new X01Settings(301, DoubleOut: false));

        var state = rules.Start(3);

        Assert.Equal(3, state.RemainingScores.Length);
        Assert.All(state.RemainingScores, score => Assert.Equal(301, score));
    }

    [Fact]
    public void ApplyDart_SecondPlayer_OnlyChangesTheirScore()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: true));
        var state = new X01State([501, 501]);

        var result = rules.ApplyDart(state, 1, Dart.Triple(20));

        Assert.Equal(501, result.State.RemainingScores[0]);
        Assert.Equal(441, result.State.RemainingScores[1]);
    }

    [Fact]
    public void ApplyDart_DoubleOutOnOneMiss_StaysOnOne()
    {
        var rules = new X01Rules(new X01Settings(501, DoubleOut: true));
        var state = new X01State([1]);

        var result = rules.ApplyDart(state, 0, Dart.Miss);

        Assert.Equal(DartOutcome.Continue, result.Outcome);
        Assert.Equal(1, result.State.RemainingScores[0]);
    }

    [Fact]
    public void Settings_StartScore400_Throws()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new X01Settings(400, DoubleOut: false));
    }
}