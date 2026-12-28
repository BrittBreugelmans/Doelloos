using Xunit;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;

namespace Doelloos.Domain.Tests.Games.TestGames;

// User Story 4: a game that exists only in the tests plugs into the shared Game<TState>
// without any change to Game, the contract or the 501/301 code.
// Scenario 2 (the X01 tests run unchanged) is the rest of this test project passing, plus
// T027: `git diff --stat` shows no change in the X01 folders.
public class ExtensibilityTests
{
    private static Game<FirstToHundredState> Start(params string[] players) =>
        Game<FirstToHundredState>.Start(new FirstToHundredRules(), players);

    private static void ThrowTurn(Game<FirstToHundredState> game, Dart first, Dart second, Dart third)
    {
        game.Throw(first);
        game.Throw(second);
        game.Throw(third);
        game.ConfirmTurn();
    }

    [Fact]
    public void TestGame_DartsTurnsUndoAndWin_BehaveAsIn501()
    {
        var game = Start("Anna", "Bob");

        // Darts count with the test game's own rule: they add up.
        ThrowTurn(game, Dart.Triple(20), Dart.Single(5), Dart.Miss);
        Assert.Equal([65, 0], game.State.Totals);

        // The turn passed after confirmation, as in 501.
        Assert.Equal(1, game.CurrentPlayer);

        // Undo across the confirmation gives the turn back to Anna, as in 501.
        game.Undo();
        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal([Dart.Triple(20), Dart.Single(5)], game.CurrentTurn.Darts);
        Assert.Equal([65, 0], game.State.Totals);

        game.Throw(Dart.Single(1));
        game.ConfirmTurn();
        ThrowTurn(game, Dart.Single(20), Dart.Single(20), Dart.Single(20));   // Bob: 60
        Assert.Equal([66, 60], game.State.Totals);

        // Anna reaches 100 or more on her second dart: the game ends at once, as in 501.
        game.Throw(Dart.Triple(10));
        game.Throw(Dart.Single(10));

        Assert.Equal([106, 60], game.State.Totals);
        Assert.Equal(GameStatus.Finished, game.Status);
        Assert.Equal([0], game.Winners);
        Assert.Throws<InvalidOperationException>(() => game.Throw(Dart.Single(1)));
    }

    [Fact]
    public void TestGame_ThreePlayers_TurnOrderWrapsAround()
    {
        var game = Start("Anna", "Bob", "Cas");

        ThrowTurn(game, Dart.Single(1), Dart.Single(1), Dart.Single(1));
        ThrowTurn(game, Dart.Single(2), Dart.Single(2), Dart.Single(2));
        ThrowTurn(game, Dart.Single(3), Dart.Single(3), Dart.Single(3));

        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal([3, 6, 9], game.State.Totals);
    }

    [Fact]
    public void TestGame_UndoAfterWin_ReopensGame()
    {
        var game = Start("Anna");
        game.Throw(Dart.Triple(20));
        game.Throw(Dart.Triple(20));
        Assert.Equal(GameStatus.Finished, game.Status);

        game.Undo();

        Assert.Equal(GameStatus.InProgress, game.Status);
        Assert.Empty(game.Winners);
        Assert.Equal([60], game.State.Totals);
    }

    [Fact]
    public void TestGame_InvalidSetup_IsRefusedByTheSharedSetup()
    {
        Assert.Throws<ArgumentException>(() => Start());
        Assert.Throws<ArgumentException>(() => Start("Jan", "jan"));
    }
}
