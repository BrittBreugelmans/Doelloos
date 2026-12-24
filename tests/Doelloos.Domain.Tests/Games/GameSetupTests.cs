using Xunit;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;
using Doelloos.Domain.Games.X01;
using Doelloos.Domain.Tests.Games.X01;

namespace Doelloos.Domain.Tests.Games;

public class GameSetupTests
{
    private static Game<X01State> Start501(params string[] players) =>
        X01GameHelper.Start(501, doubleOut: true, players);

    [Fact]
    public void ValidSetup_OnStart_EveryoneStartsOn501AndFirstPlayerThrowsFirst()
    {
        var game = Start501("Anna", "Ben", "Cas");

        Assert.Equal([501, 501, 501], game.State.RemainingScores);
        Assert.Equal(["Anna", "Ben", "Cas"], game.Players);
        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    [Fact]
    public void NoPlayers_OnStart_IsRefused()
    {
        Assert.Equal([SetupError.NoPlayers], GameSetup.Validate([], minPlayers: 1));
        Assert.Throws<ArgumentException>(() => Start501());
    }

    [Fact]
    public void SixPlayers_OnStart_IsRefused()
    {
        string[] players = ["Anna", "Ben", "Cas", "Dirk", "Eva", "Fien"];

        Assert.Equal([SetupError.TooManyPlayers], GameSetup.Validate(players, minPlayers: 1));
        Assert.Throws<ArgumentException>(() => Start501(players));
    }

    [Fact]
    public void SameNameInOtherCase_OnStart_IsRefusedAsDuplicate()
    {
        Assert.Equal([SetupError.DuplicateName], GameSetup.Validate(["Jan", "jan"], minPlayers: 1));
        Assert.Throws<ArgumentException>(() => Start501("Jan", "jan"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void EmptyName_OnStart_IsRefused(string emptyName)
    {
        Assert.Equal([SetupError.EmptyName], GameSetup.Validate(["Anna", emptyName], minPlayers: 1));
        Assert.Throws<ArgumentException>(() => Start501("Anna", emptyName));
    }

    [Fact]
    public void RunningGame_ChangedCopyOfSettings_DoesNotAffectGame()
    {
        // X01Settings is a record: its values cannot be set after creation (the compiler refuses
        // `settings.DoubleOut = false`), and X01Rules does not expose its settings. The only way to
        // "change" them is a copy with `with`, which the running game never sees.
        var settings = new X01Settings(301, DoubleOut: true);
        var game = Game<X01State>.Start(new X01Rules(settings), ["Anna"]);

        var changed = settings with { DoubleOut = false };

        Assert.False(changed.DoubleOut);
        Assert.True(settings.DoubleOut);

        // Still double out: reaching 0 with a single 20 on 40 is a bust.
        X01GameHelper.ThrowAll(game,
            Dart.Triple(20), Dart.Triple(20), Dart.Triple(20),
            Dart.Triple(20), Dart.Single(20), Dart.Single(1));
        game.Throw(Dart.Single(20));
        game.Throw(Dart.Single(20));

        Assert.True(game.CurrentTurn.IsBust);
        Assert.Equal(40, game.State.RemainingScores[0]);
    }

    [Fact]
    public void RunningGame_ChangedPlayerArray_DoesNotAffectOrder()
    {
        string[] players = ["Anna", "Ben"];
        var game = Start501(players);

        players[0] = "Ben";
        players[1] = "Anna";

        Assert.Equal(["Anna", "Ben"], game.Players);
    }

    [Fact]
    public void OnePlayer_On501Start_StartsSoloGame()
    {
        var game = Start501("Anna");

        Assert.Equal([501], game.State.RemainingScores);
        Assert.Equal(0, game.CurrentPlayer);
        Assert.Equal(GameStatus.InProgress, game.Status);
    }

    [Fact]
    public void FewerPlayersThanRulesNeed_IsRefused()
    {
        Assert.Equal([SetupError.TooFewPlayers], GameSetup.Validate(["Anna"], minPlayers: 2));
    }

    [Fact]
    public void NamesWithSpaces_OnStart_AreTrimmed()
    {
        var game = Start501(" Anna ", "Ben  ");

        Assert.Equal(["Anna", "Ben"], game.Players);
    }

    [Fact]
    public void SameNameWithSpacesAndOtherCase_OnStart_IsRefusedAsDuplicate()
    {
        Assert.Equal([SetupError.DuplicateName], GameSetup.Validate(["Jan", " jan "], minPlayers: 1));
        Assert.Throws<ArgumentException>(() => Start501("Jan", " jan "));
    }
}
