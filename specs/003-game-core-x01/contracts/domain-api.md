# Contract: Public API of the Game Core

**Feature**: [../spec.md](../spec.md) | **Date**: 2026-12-19

`Doelloos.Domain` is a library; its public types are this feature's interface. The play
screen (phase 2, through the API) and every later game build on these members. Signatures
only; behaviour is defined by the spec and [../data-model.md](../data-model.md).

## `Doelloos.Domain.Darts`

```csharp
public enum Multiplier { Single = 1, Double = 2, Triple = 3 }

public readonly record struct Dart
{
    public const int BullSegment = 25;

    public int Segment { get; }            // 1–20, 25 or 0
    public Multiplier Multiplier { get; }
    public int Value { get; }               // Segment × Multiplier
    public bool IsDouble { get; }           // double 1–20 or inner bull

    public static Dart Miss { get; }
    public static Dart OuterBull { get; }
    public static Dart InnerBull { get; }
    public static Dart Single(int segment); // 1–20, else ArgumentOutOfRangeException
    public static Dart Double(int segment); // 1–20
    public static Dart Triple(int segment); // 1–20
    public static bool TryCreate(int segment, Multiplier multiplier, out Dart? dart);
}
```

## `Doelloos.Domain.Games`

```csharp
public interface IGameRules<TState>
{
    int MinPlayers { get; }
    TState Start(int playerCount);
    DartResult<TState> ApplyDart(TState state, int player, Dart dart);
}

public enum DartOutcome { Continue, Bust, Win }

public sealed record DartResult<TState>(DartOutcome Outcome, TState State, IReadOnlyList<int> Winners)
{
    public static DartResult<TState> Continue(TState state);
    public static DartResult<TState> Bust(TState state);
    public static DartResult<TState> Win(TState state, params IReadOnlyList<int> winners);
}

public enum GameStatus { InProgress, Finished, Closed, Abandoned }
public enum TurnStatus { Open, Complete }
public sealed record Turn(int Player, IReadOnlyList<Dart> Darts, TurnStatus Status, bool IsBust);

public enum SetupError { NoPlayers, TooFewPlayers, TooManyPlayers, EmptyName, DuplicateName }

public static class GameSetup
{
    public const int MaxPlayers = 5;
    public static IReadOnlyList<SetupError> Validate(IReadOnlyList<string> playerNames, int minPlayers);
}

public sealed class Game<TState>
{
    public static Game<TState> Start(IGameRules<TState> rules, IReadOnlyList<string> playerNames);

    public IGameRules<TState> Rules { get; }
    public IReadOnlyList<string> Players { get; }
    public GameStatus Status { get; }
    public TState State { get; }
    public Turn CurrentTurn { get; }
    public int CurrentPlayer { get; }
    public IReadOnlyList<int> Winners { get; }

    public void Throw(Dart dart);                 // FR-003, FR-011
    public void ConfirmTurn();                    // FR-004
    public void CorrectDart(int index, Dart dart); // FR-019; index within CurrentTurn.Darts
    public void Undo();                           // FR-014, FR-015
    public void Close();                          // FR-012
    public void Abandon();                        // FR-013
}
```

## `Doelloos.Domain.Games.X01`

```csharp
public sealed record X01Settings(int StartScore, bool DoubleOut); // StartScore 501 or 301
public sealed record X01State(ImmutableArray<int> RemainingScores);
public sealed class X01Rules(X01Settings settings) : IGameRules<X01State>;
```

## Refusals

| Situation | Behaviour |
|-----------|-----------|
| Invalid setup | `GameSetup.Validate` lists the errors; `Game.Start` throws `ArgumentException` |
| Impossible dart | `Dart.Single/Double/Triple` throw `ArgumentOutOfRangeException`; `TryCreate` returns `false` |
| Dart when the turn is complete or the game is not in progress | `InvalidOperationException`, game unchanged |
| Confirm when the turn is not complete | `InvalidOperationException` |
| Correct a dart outside the current turn, or in a closed or abandoned game | `InvalidOperationException` |
| Undo with no darts, or in a closed or abandoned game | No-op |
| `X01Settings.StartScore` other than 501 or 301 | `ArgumentOutOfRangeException` |
