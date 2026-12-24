using Doelloos.Domain.Darts;

namespace Doelloos.Domain.Games;

public sealed class Game<TState>
{
    private const int DartsPerTurn = 3;

    private readonly List<List<Dart>> _turns = [[]];
    private bool _closed;
    private bool _abandoned;

    private Game(IGameRules<TState> rules, IReadOnlyList<string> names)
    {
        Rules = rules;
        Players = names;
        Recalculate();
    }

    public IGameRules<TState> Rules { get; }
    public IReadOnlyList<string> Players { get; }

    public TState State { get; private set; } = default!;
    public Turn CurrentTurn { get; private set; } = default!;
    public IReadOnlyList<int> Winners { get; private set; } = [];

    public int CurrentPlayer => CurrentTurn.Player;

    public GameStatus Status => _abandoned ? GameStatus.Abandoned :
        _closed ? GameStatus.Closed :
        Winners.Count > 0 ? GameStatus.Finished : GameStatus.InProgress;

    public static Game<TState> Start(IGameRules<TState> rules, IReadOnlyList<string> playerNames)
    {
        var errors = GameSetup.Validate(playerNames, rules.MinPlayers);
        if (errors.Count > 0)
            throw new ArgumentException($"Invalid game setup: {string.Join(", ", errors)}", nameof(playerNames));

        var names = playerNames.Select(name => name.Trim()).ToList();
        return new(rules, names);
    }

    public void Throw(Dart dart)
    {
        if (Status != GameStatus.InProgress) throw new InvalidOperationException("Game is not in progress");

        if (CurrentTurn.Status == TurnStatus.Complete) throw new InvalidOperationException("Turn is complete");

        _turns[^1].Add(dart);
        Recalculate();
    }

    public void ConfirmTurn()
    {
        if (Status != GameStatus.InProgress) throw new InvalidOperationException("Game is not in progress");
        if (CurrentTurn.Status == TurnStatus.Open) throw new InvalidOperationException("Turn is not complete");
        _turns.Add([]);
        Recalculate();
    }

    public void Close()
    {
        if (Status != GameStatus.Finished) throw new InvalidOperationException("Game is not finished");
        _closed = true;
    }

    public void Abandon()
    {
        if (Status != GameStatus.InProgress) throw new InvalidOperationException("Game is not in progress");
        _abandoned = true;
    }

    public void Undo()
    {
        if (Status is GameStatus.Abandoned or GameStatus.Closed) return;

        if (_turns[^1].Count == 0 && _turns.Count > 1)
        {
            _turns.RemoveAt(_turns.Count - 1);
        }

        if (_turns[^1].Count == 0) return;

        _turns[^1].RemoveAt(_turns[^1].Count - 1);
        Recalculate();
    }

    public void CorrectDart(int index, Dart dart)
    {
        if (Status is GameStatus.Abandoned or GameStatus.Closed) throw new InvalidOperationException("Game is abandoned or closed");

        if (index < 0 || index >= _turns[^1].Count) throw new InvalidOperationException("Only a dart of the current, unconfirmed turn can be corrected");

        _turns[^1][index] = dart;

        Recalculate();
    }

    private void Recalculate()
    {
        var state = Rules.Start(Players.Count);
        IReadOnlyList<int> winners = [];

        for (var t = 0; t < _turns.Count; t++)
        {
            var player = t % Players.Count;
            var turnStart = state;
            var kept = new List<Dart>();
            var bust = false;

            foreach (var dart in _turns[t])
            {
                var result = Rules.ApplyDart(state, player, dart);
                kept.Add(dart);

                if (result.Outcome == DartOutcome.Bust)
                {
                    state = turnStart;
                    bust = true;
                    break;
                }

                state = result.State;

                if (result.Outcome == DartOutcome.Win)
                {
                    winners = result.Winners;
                    break;
                }
            }

            _turns[t] = kept;
            var complete = bust || winners.Count > 0 || kept.Count == DartsPerTurn;
            CurrentTurn = new Turn(player, kept, complete ? TurnStatus.Complete : TurnStatus.Open, bust);
        }

        State = state;
        Winners = winners;
    }
}