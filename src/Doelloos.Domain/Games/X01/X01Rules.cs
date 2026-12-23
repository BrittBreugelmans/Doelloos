using Doelloos.Domain.Darts;

namespace Doelloos.Domain.Games.X01;

public sealed class X01Rules(X01Settings settings) : IGameRules<X01State>
{
    public int MinPlayers => 1;

    public X01State Start(int playerCount) =>
        new([.. Enumerable.Repeat(settings.StartScore, playerCount)]);

    public DartResult<X01State> ApplyDart(X01State state, int player, Dart dart)
    {
        var left = state.RemainingScores[player] - dart.Value;

        if (left < 0) return DartResult<X01State>.Bust(state);

        if (settings.DoubleOut && left == 1 && dart.Value != 0) return DartResult<X01State>.Bust(state);

        var next = new X01State(state.RemainingScores.SetItem(player, left));
        if (left == 0)
        {
            if(!settings.DoubleOut || dart.IsDouble) return DartResult<X01State>.Win(next, player);

            return DartResult<X01State>.Bust(state);
        }

        return DartResult<X01State>.Continue(next);
    }
}