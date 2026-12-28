using System.Collections.Immutable;

namespace Doelloos.Domain.Games.X01;

public sealed record X01State(ImmutableArray<int> RemainingScores);