using Xunit;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;
using Doelloos.Domain.Games.X01;
using Doelloos.Domain.Tests.Games.X01;

namespace Doelloos.Domain.Tests.Games;

public class UndoTests
{
    // Route for a solo 301 game: after these darts the player is on 40.
    private static readonly Dart[] ToForty =
    [
        Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
        Dart.Triple(20), Dart.Single(20), Dart.Single(1),
    ];

    private static Game<X01State> SoloOnForty()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        X01GameHelper.ThrowAll(game, ToForty);
        return game;
    }

    [Fact]
    public void Undo_AfterMistakenDart_RemovesDartAndRestoresScore()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        game.Throw(Dart.Triple(20));
        game.Throw(Dart.Single(20));

        game.Undo();

        Assert.Equal(241, game.State.RemainingScores[0]);
        Assert.Equal([Dart.Triple(20)], game.CurrentTurn.Darts);
    }

    [Fact]
    public void Undo_AfterBust_CancelsBustAndReopensTurn()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Single(20));
        game.Throw(Dart.Single(20));
        Assert.True(game.CurrentTurn.IsBust);

        game.Undo();

        Assert.Equal(20, game.State.RemainingScores[0]);
        Assert.False(game.CurrentTurn.IsBust);
        Assert.Equal(TurnStatus.Open, game.CurrentTurn.Status);
        Assert.Equal([Dart.Single(20)], game.CurrentTurn.Darts);
    }

    [Fact]
    public void Undo_AfterTurnPassed_PreviousPlayerIsUpAgain()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna", "Bob");
        X01GameHelper.ThrowAll(game, Dart.Triple(20), Dart.Single(5), Dart.Single(1));
        Assert.Equal(1, game.CurrentPlayer);

        game.Undo();

        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal([Dart.Triple(20), Dart.Single(5)], game.CurrentTurn.Darts);
        Assert.Equal([236, 301], game.State.RemainingScores);
    }

    [Fact]
    public void Undo_AfterWinningDart_ReopensGameAndClearsWinner()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Double(20));
        Assert.Equal(GameStatus.Finished, game.Status);

        game.Undo();

        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Empty(game.Winners);
        Assert.Equal(40, game.State.RemainingScores[0]);
    }

    [Fact]
    public void Undo_WithNoDarts_ChangesNothing()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");

        game.Undo();

        Assert.Equal([301], game.State.RemainingScores);
        Assert.Equal(0, game.CurrentPlayer);
        Assert.Empty(game.CurrentTurn.Darts);
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    [Fact]
    public void Undo_Repeatedly_RemovesNewestDartFirst()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna");
        game.Throw(Dart.Single(1));
        game.Throw(Dart.Single(2));
        game.Throw(Dart.Single(3));

        game.Undo();
        Assert.Equal([Dart.Single(1), Dart.Single(2)], game.CurrentTurn.Darts);

        game.Undo();
        Assert.Equal([Dart.Single(1)], game.CurrentTurn.Darts);
    }

    [Fact]
    public void Undo_InClosedGame_ChangesNothing()
    {
        var game = SoloOnForty();
        game.Throw(Dart.Double(20));
        game.Close();

        game.Undo();

        Assert.Equal(GameStatus.Closed, game.Status);
        Assert.Equal([0], game.Winners);
        Assert.Equal(0, game.State.RemainingScores[0]);
    }

    [Fact]
    public void Undo_AfterConfirmedTurn_ReopensItUnconfirmed()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna", "Bob");
        X01GameHelper.ThrowAll(game, Dart.Single(1), Dart.Single(1), Dart.Single(1));

        game.Undo();

        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal(TurnStatus.Open, game.CurrentTurn.Status);

        game.Throw(Dart.Single(20));

        Assert.Equal([Dart.Single(1), Dart.Single(1), Dart.Single(20)], game.CurrentTurn.Darts);
        Assert.Equal(279, game.State.RemainingScores[0]);
    }

    [Fact]
    public void Undo_BackToBeforeFirstDart_GivesStartingGame()
    {
        var game = X01GameHelper.Start(301, doubleOut: true, "Anna", "Bob");
        game.Throw(Dart.Triple(20));
        game.Throw(Dart.Single(20));

        game.Undo();
        game.Undo();

        Assert.Equal([301, 301], game.State.RemainingScores);
        Assert.Equal(0, game.CurrentPlayer);
        Assert.Empty(game.CurrentTurn.Darts);
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    // SC-003: complete games for the replay comparison below.
    private static readonly Dictionary<string, (string[] Players, Dart[] Darts)> Games = new()
    {
        ["SoloWithWin"] = (["Anna"],
        [
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1),
            Dart.Double(20),
        ]),
        ["TwoPlayersWithBustAndWin"] = (["Anna", "Bob"],
        [
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Single(1), Dart.Single(1), Dart.Single(1),
            Dart.Triple(20), Dart.Triple(20),
            Dart.Single(5), Dart.Single(5), Dart.Single(5),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1),
            Dart.Miss, Dart.Miss, Dart.Miss,
            Dart.Double(20),
        ]),
        ["ThreePlayersUnfinished"] = (["Anna", "Bob", "Cas"],
        [
            Dart.Triple(20), Dart.Single(1), Dart.Single(1),
            Dart.Single(20), Dart.Single(20), Dart.Single(20),
            Dart.Triple(19), Dart.Triple(19), Dart.Triple(19),
            Dart.Single(1), Dart.Single(2),
        ]),
    };

    [Theory]
    [InlineData("SoloWithWin")]
    [InlineData("TwoPlayersWithBustAndWin")]
    [InlineData("ThreePlayersUnfinished")]
    public void Undo_KTimes_EqualsGameWithoutLastKDarts(string name)
    {
        var (players, darts) = Games[name];

        for (var k = 0; k <= darts.Length; k++)
        {
            var undone = X01GameHelper.Start(301, doubleOut: true, players);
            X01GameHelper.ThrowAll(undone, darts);
            for (var i = 0; i < k; i++)
                undone.Undo();

            var expected = X01GameHelper.Start(301, doubleOut: true, players);
            X01GameHelper.ThrowAll(expected, darts[..^k]);

            AssertSameGame(expected, undone);
        }
    }

    // Compare value by value: X01State holds an ImmutableArray, which compares by reference.
    private static void AssertSameGame(Game<X01State> expected, Game<X01State> actual)
    {
        Assert.Equal<int>(expected.State.RemainingScores, actual.State.RemainingScores);
        Assert.Equal(expected.CurrentPlayer, actual.CurrentPlayer);
        Assert.Equal(expected.CurrentTurn.Darts, actual.CurrentTurn.Darts);
        Assert.Equal(expected.CurrentTurn.Status, actual.CurrentTurn.Status);
        Assert.Equal(expected.CurrentTurn.IsBust, actual.CurrentTurn.IsBust);
        Assert.Equal(expected.Status, actual.Status);
        Assert.Equal(expected.Winners, actual.Winners);
    }
}
