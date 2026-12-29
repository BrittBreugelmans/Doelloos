using Doelloos.Domain.Darts;

namespace Doelloos.Domain.Games;

public sealed class Game<TState>
{
    private const int DartsPerTurn = 3;

    private readonly List<List<Dart>> _turns;
    private bool _closed;
    private bool _abandoned;

    private Game(IGameRules<TState> rules, IReadOnlyList<string> names, IReadOnlyList<IReadOnlyList<Dart>> turns)
    {
        Rules = rules;
        Players = names;
        _turns = turns.Select(turn => turn.ToList()).ToList();
        Recalculate();
    }

    public IGameRules<TState> Rules { get; }
    public IReadOnlyList<string> Players { get; }

    public TState State { get; private set; } = default!;
    public Turn CurrentTurn => Turns[^1];
    public IReadOnlyList<int> Winners { get; private set; } = [];
    public IReadOnlyList<Turn> Turns { get; private set; } = [];

    public int CurrentPlayer => CurrentTurn.Player;

    public GameStatus Status => _abandoned ? GameStatus.Abandoned :
        _closed ? GameStatus.Closed :
        Winners.Count > 0 ? GameStatus.Finished : GameStatus.InProgress;

    private static List<string> ValidateNames(IGameRules<TState> rules, IReadOnlyList<string> playerNames)
    {
        var errors = GameSetup.Validate(playerNames, rules.MinPlayers);
        if (errors.Count > 0)
            throw new ArgumentException($"Invalid game setup: {string.Join(", ", errors)}", nameof(playerNames));

        return playerNames.Select(name => name.Trim()).ToList();
    }

    public static Game<TState> Start(IGameRules<TState> rules, IReadOnlyList<string> playerNames) => new(rules, ValidateNames(rules, playerNames), [[]]);

    public void Throw(Dart dart)
    {
        if (Status != GameStatus.InProgress) throw new InvalidOperationException("Game is not in progress");

        if (CurrentTurn.Status == TurnStatus.Complete) throw new InvalidOperationException("Turn is complete");

        _turns[^1].Add(dart);
        Recalculate();
    }

    public static Game<TState> Restore(IGameRules<TState> rules, IReadOnlyList<string> playerNames,
        IReadOnlyList<IReadOnlyList<Dart>> turns, bool closed, bool abandoned)
    {
        var names = ValidateNames(rules, playerNames);

        //TODO voor de replay: closed en abandoned, geen beurten, een beurt met te veel darts
        if (closed && abandoned) throw new ArgumentException("Game can't be closed and abandoned at the same time");
        if (turns.Count == 0) throw new ArgumentException("Turns must have at least one turn");

        var game = new Game<TState>(rules, names, turns);

        var dartsIn = turns.Sum(turn => turn.Count);
        var dartsKept = game.Turns.Sum(turn => turn.Darts.Count);
        if (dartsIn != dartsKept) throw new ArgumentException("Darts must have the same number of turns");

        

        //TODO na de replay: weggevallen darts, een beurt na de winst, closed zonder winnaar, abandoned met winnaar

        game._closed = closed;
        game._abandoned = abandoned;
        return game;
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
        List<Turn> turns = [];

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
            turns.Add(new Turn(player, kept, complete ? TurnStatus.Complete : TurnStatus.Open, bust));
            if (winners.Count > 0) break;
        }

        State = state;
        Winners = winners;
        Turns = turns;
    }
}