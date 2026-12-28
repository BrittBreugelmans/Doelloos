using Doelloos.Domain.Darts;

namespace Doelloos.Domain.Games;

public enum TurnStatus
{
    Open,
    Complete
}

public sealed record Turn(int Player, IReadOnlyList<Dart> Darts, TurnStatus Status, bool IsBust);