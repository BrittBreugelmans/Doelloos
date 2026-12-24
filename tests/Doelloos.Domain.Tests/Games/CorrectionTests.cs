using Xunit;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;
using Doelloos.Domain.Games.X01;
using Doelloos.Domain.Tests.Games.X01;

namespace Doelloos.Domain.Tests.Games;

public class CorrectionTests
{
    // Solo 301 game with double out, after a full turn of 180 and one more full turn.
    private static Game<X01State> SoloOn(params Dart[] secondTurn)
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game, Dart.Triple(20), Dart.Triple(20), Dart.Triple(20));
        X01GameHelper.ThrowAll(game, secondTurn);
        return game;
    }

    private static Game<X01State> SoloOnHundred() => SoloOn(Dart.Single(20), Dart.Single(1), Dart.Miss);

    private static Game<X01State> SoloOnForty() => SoloOn(Dart.Triple(20), Dart.Single(20), Dart.Single(1));

    [Fact]
    public void CorrectDart_FirstDartToTripleFive_RecalculatesTurnAndKeepsOtherDarts()
    {
        var game = SoloOnHundred();
        game.Throw(Dart.Single(5));
        game.Throw(Dart.Single(20));
        game.Throw(Dart.Single(1));

        game.CorrectDart(0, Dart.Triple(5));

        Assert.Equal(64, game.State.RemainingScores[0]);
        Assert.Equal([Dart.Triple(5), Dart.Single(20), Dart.Single(1)], game.CurrentTurn.Darts);
    }

    [Fact]
    public void DoubleOut_CorrectionIntoBust_EndsTurnAndRemovesLaterDarts()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Single(5));
        game.Throw(Dart.Single(10));
        game.Throw(Dart.Single(1));

        game.CorrectDart(0, Dart.Triple(20));

        Assert.Equal(40, game.State.RemainingScores[0]);
        Assert.Equal([Dart.Triple(20)], game.CurrentTurn.Darts);
        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Complete, game.CurrentTurn.Status);
    }

    [Fact]
    public void CorrectDart_InConfirmedTurn_IsRefused()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna", "Bob");
        X01GameHelper.ThrowAll(game, Dart.Single(1), Dart.Single(2), Dart.Single(3));

        Assert.Throws<InvalidOperationException>(() => game.CorrectDart(0, Dart.Single(20)));
        Assert.Equal([295, 301], game.State.RemainingScores);
    }

    [Fact]
    public void CorrectDart_WinningDartToNonWinning_PutsGameBackInProgress()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Double(20));

        game.CorrectDart(0, Dart.Single(20));

        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Empty(game.Winners);
        Assert.Equal(20, game.State.RemainingScores[0]);
        Assert.Equal(TurnStatus.Open, game.CurrentTurn.Status);
    }

    [Fact]
    public void CorrectDart_InFinishedGame_IsAllowedUntilClosed()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Single(10));
        game.Throw(Dart.Double(15));
        Assert.Equal(GameStatus.Finished, game.Status);

        game.CorrectDart(0, Dart.Double(5));

        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal([0], game.Winners);
        Assert.Equal([Dart.Double(5), Dart.Double(15)], game.CurrentTurn.Darts);
    }

    [Fact]
    public void CorrectDart_AfterClose_IsRefused()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Double(20));
        game.Close();

        Assert.Throws<InvalidOperationException>(() => game.CorrectDart(0, Dart.Single(20)));
        Assert.Equal(GameStatus.Closed, game.Status);
    }

    [Fact]
    public void CorrectDart_AfterAbandon_IsRefused()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        game.Throw(Dart.Single(20));
        game.Abandon();

        Assert.Throws<InvalidOperationException>(() => game.CorrectDart(0, Dart.Single(1)));
        Assert.Equal(GameStatus.Abandoned, game.Status);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    [InlineData(3)]
    public void CorrectDart_IndexOutsideCurrentTurn_IsRefused(int index)
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        game.Throw(Dart.Single(20));

        Assert.Throws<InvalidOperationException>(() => game.CorrectDart(index, Dart.Single(1)));
        Assert.Equal([Dart.Single(20)], game.CurrentTurn.Darts);
    }
}
