using System.Collections.Immutable;
using Doelloos.Domain.Darts;
using Doelloos.Domain.Games;

namespace Doelloos.Domain.Tests.Games.TestGames;

public sealed record FirstToHundredState(ImmutableArray<int> Totals);

public sealed class FirstToHundredRules : IGameRules<FirstToHundredState>
{
    private const int Target = 100;

    public int MinPlayers => 1;

    public FirstToHundredState Start(int playerCount) => new ([..Enumerable.Repeat(0, playerCount)]);

    public DartResult<FirstToHundredState> ApplyDart(FirstToHundredState state, int player, Dart dart)
    {
        var left = state.Totals[player] + dart.Value;

        var next = new FirstToHundredState(state.Totals.SetItem(player, left));
        if (left >= Target) return DartResult<FirstToHundredState>.Win(next, player);
        return DartResult<FirstToHundredState>.Continue(next);
    }
}