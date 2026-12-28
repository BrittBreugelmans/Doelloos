using Doelloos.Domain.Darts;
using Doelloos.Domain.Games.X01;
using Doelloos.Domain.Games;

namespace Doelloos.Domain.Tests.Games.X01;

internal static class X01GameHelper
{
    public static Game<X01State> Start(int startScore, bool doubleOut, params string[] players) =>
        Game<X01State>.Start(new X01Rules(new X01Settings(startScore, doubleOut)), players);

    public static void ThrowAll(Game<X01State> game, params Dart[] darts)
    {
        foreach (var dart in darts)
        {
            game.Throw(dart);

            if (game.Status == GameStatus.InProgress && game.CurrentTurn.Status == TurnStatus.Complete)
            {
                game.ConfirmTurn();
            }
        }
    }
}