namespace Doelloos.Domain.Games;

public enum DartOutcome
{
    Continue,
    Bust,
    Win
}

public sealed record DartResult<TState>(DartOutcome Outcome, TState State, IReadOnlyList<int> Winners)
{
    public static DartResult<TState> Continue(TState state) => new(DartOutcome.Continue, state, []);
    public static DartResult<TState> Win(TState state, params IReadOnlyList<int> winners) => new(DartOutcome.Win, state, winners);
    public static DartResult<TState> Bust(TState state) => new(DartOutcome.Bust, state, []);
}