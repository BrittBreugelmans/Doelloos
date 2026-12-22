using Doelloos.Domain.Darts;

namespace Doelloos.Domain.Games;

public interface IGameRules<TState>
{
    int MinPlayers { get; }
    TState Start(int playerCount);
    DartResult<TState> ApplyDart(TState state, int player, Dart dart);
}