using Xunit;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;
using Doelloos.Domain.Games.X01;

namespace Doelloos.Domain.Tests.Games.X01;

public class X01ScoringTests
{
    [Fact]
    public void DoubleOut_OnFortyWithDoubleTwenty_Wins()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1));

        game.Throw(Dart.Double(20));

        Assert.Equal(0, game.State.RemainingScores[0]);
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal([0], game.Winners);
    }

    [Fact]
    public void NoDoubleOut_OnSixtyWithTripleTwenty_Wins()
    {
        var game = X01GameHelper.Start(301, doubleOut: false, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(1));

        game.Throw(Dart.Triple(20));

        Assert.Equal(0, game.State.RemainingScores[0]);
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal([0], game.Winners);
    }

    [Fact]
    public void DoubleOut_OnFortyWithTwoSingleTwenties_Busts()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1));

        game.Throw(Dart.Single(20));
        game.Throw(Dart.Single(20));

        Assert.Equal(40, game.State.RemainingScores[0]);
        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Complete, game.CurrentTurn.Status);
    }

    [Fact]
    public void DoubleOut_OnFortyWith2SingleTwenties2Players_Busts()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, ["Anna", "Bob"]);

        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Miss, Dart.Miss, Dart.Miss,
            Dart.Triple(20), Dart.Single(20), Dart.Single(1),
            Dart.Miss, Dart.Miss, Dart.Miss);

        game.Throw(Dart.Single(20));
        game.Throw(Dart.Single(20));

        Assert.Equal(40, game.State.RemainingScores[0]);
        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Complete, game.CurrentTurn.Status);

        game.ConfirmTurn();

        Assert.Equal(1, game.CurrentPlayer);
        Assert.Equal(40, game.State.RemainingScores[0]);
    }

    [Fact]
    public void DoubleOut_OnThirtyTwoWithSingleTwentyAndSingleEleven_Busts()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Triple(9), Dart.Single(2));

        game.Throw(Dart.Single(20));
        game.Throw(Dart.Single(11));

        Assert.Equal(32, game.State.RemainingScores[0]);
        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Complete, game.CurrentTurn.Status);
    }

    [Fact]
    public void DoubleOut_OnTenWithSingle20_Busts()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Triple(13), Dart.Single(12));

        game.Throw(Dart.Single(20));

        Assert.Equal(10, game.State.RemainingScores[0]);
        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Complete, game.CurrentTurn.Status);
    }

    [Fact]
    public void NoDoubleOut_OnThreeWithSingleOneAndSingleTwo_Wins()
    {
        var game = X01GameHelper.Start(301, doubleOut: false, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Triple(19), Dart.Single(1));

        game.Throw(Dart.Single(1));
        game.Throw(Dart.Single(2));

        Assert.Equal(0, game.State.RemainingScores[0]);
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal([0], game.Winners);
    }

    [Fact]
    public void ThreeHundredAndOne_OnGameStart_EveryPlayerStartsOnThreeHundredAndOne()
    {
        var game = X01GameHelper.Start(301, doubleOut: false, ["Anna", "Bob", "Peter"]);

        Assert.Equal([301, 301, 301], game.State.RemainingScores);
        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    [Fact]
    public void ThreePlayers_AfterLastPlayersTurn_FirstPlayerIsUpAgain()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, ["Anna", "Bob", "Peter"]);

        X01GameHelper.ThrowAll(game, Dart.Single(1), Dart.Single(1), Dart.Single(1));
        Assert.Equal(1, game.CurrentPlayer);

        X01GameHelper.ThrowAll(game, Dart.Single(1), Dart.Single(1), Dart.Single(1));
        Assert.Equal(2, game.CurrentPlayer);

        X01GameHelper.ThrowAll(game, Dart.Single(1), Dart.Single(1), Dart.Single(1));
        Assert.Equal(0, game.CurrentPlayer);
    }

    [Fact]
    public void DoubleOut_AfterWinWithFirstDart_RefusesNextDart()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1));

        game.Throw(Dart.Double(20));

        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Throws<InvalidOperationException>(() => game.Throw(Dart.Single(1)));
    }

    [Fact]
    public void Miss_OnGameStart_CountsAsDartAndKeepsScore()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");

        game.Throw(Dart.Miss);

        Assert.Equal(301, game.State.RemainingScores[0]);
        Assert.Single(game.CurrentTurn.Darts);
    }

    [Fact]
    public void FourthDart_BeforeConfirm_IsRefusedAndKeepsGameUnchanged()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        game.Throw(Dart.Single(1));
        game.Throw(Dart.Single(1));
        game.Throw(Dart.Single(1));

        Assert.Throws<InvalidOperationException>(() => game.Throw(Dart.Single(20)));

        Assert.Equal(298, game.State.RemainingScores[0]);
        Assert.Equal(3, game.CurrentTurn.Darts.Count);
    }

    [Fact]
    public void BustOnFirstDart_AfterConfirm_NextPlayerIsUp()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, ["Anna", "Bob"]);
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Miss, Dart.Miss, Dart.Miss,
            Dart.Triple(20), Dart.Triple(13), Dart.Single(12),
            Dart.Miss, Dart.Miss, Dart.Miss);

        game.Throw(Dart.Single(20));

        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Complete, game.CurrentTurn.Status);

        game.ConfirmTurn();

        Assert.Equal(1, game.CurrentPlayer);
        Assert.Equal(10, game.State.RemainingScores[0]);
    }

    [Fact]
    public void SoloGame_AfterTurn_SamePlayerStartsEmptyTurn()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");

        X01GameHelper.ThrowAll(game, Dart.Single(1), Dart.Single(1), Dart.Single(1));

        Assert.Equal(0, game.CurrentPlayer);
        Assert.Empty(game.CurrentTurn.Darts);
    }

    [Fact]
    public void ClosedGame_OnThrow_RefusesDart()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1));
        game.Throw(Dart.Double(20));

        game.Close();

        Assert.Equal(GameStatus.Closed, game.Status);
        Assert.Throws<InvalidOperationException>(() => game.Throw(Dart.Single(1)));
    }

    [Fact]
    public void AbandonedGame_HasNoWinnerAndRefusesDart()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");

        game.Abandon();

        Assert.Equal(GameStatus.Abandoned, game.Status);
        Assert.Empty(game.Winners);
        Assert.Throws<InvalidOperationException>(() => game.Throw(Dart.Single(1)));
    }

    [Fact]
    public void OpenTurn_OnConfirm_IsRefused()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        game.Throw(Dart.Single(1));

        Assert.Throws<InvalidOperationException>(() => game.ConfirmTurn());
    }

    [Fact]
    public void GameInProgress_OnClose_IsRefused()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");

        Assert.Throws<InvalidOperationException>(() => game.Close());
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    // SC-004: a complete 2-player 501 game with double out, one bust and one undo.
    //
    // Hand calculation (Anna | Bob):
    //  1  Anna  T20 T20 T20         501 - 180       = 321
    //  2  Bob   T20 T20 T20         501 - 180       = 321
    //  3  Anna  T20 T20 T20         321 - 180       = 141
    //  4  Bob   T20 T19 T18         321 - 171       = 150
    //  5  Anna  T20 T19, S20 entered by mistake and undone, then S4
    //                               141 - 60 - 57 - 4 = 20
    //  6  Bob   T20 T18 S20         150 - 134       = 16
    //  7  Anna  S20                 20 - 20 = 0, not a double: bust, back to 20
    //  8  Bob   S8 S4 S2            16 - 14         = 2
    //  9  Anna  D10                 20 - 20 = 0 with a double: Anna wins
    //
    // Final scores: Anna 0, Bob 2. Winner: Anna.
    [Fact]
    public void FiveOhOne_TwoPlayersWithBustAndUndo_MatchesHandCalculation()
    {
        var game = X01GameHelper.Start(501, doubleOut: true, "Anna", "Bob");

        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),   // 1 Anna
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),   // 2 Bob
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),   // 3 Anna
            Dart.Triple(20), Dart.Triple(19), Dart.Triple(18));  // 4 Bob
        Assert.Equal([141, 150], game.State.RemainingScores);

        // 5 Anna: a wrong third dart is undone and entered again.
        game.Throw(Dart.Triple(20));
        game.Throw(Dart.Triple(19));
        game.Throw(Dart.Single(20));
        game.Undo();
        game.Throw(Dart.Single(4));
        game.ConfirmTurn();
        Assert.Equal([20, 150], game.State.RemainingScores);

        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(18), Dart.Single(20));  // 6 Bob

        // 7 Anna: bust on the first dart.
        game.Throw(Dart.Single(20));
        Assert.True(game.CurrentTurn.IsBust);
        game.ConfirmTurn();
        Assert.Equal([20, 16], game.State.RemainingScores);

        X01GameHelper.ThrowAll(game,
            Dart.Single(8), Dart.Single(4), Dart.Single(2));     // 8 Bob

        game.Throw(Dart.Double(10));                              // 9 Anna

        Assert.Equal([0, 2], game.State.RemainingScores);
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal([0], game.Winners);
    }
}