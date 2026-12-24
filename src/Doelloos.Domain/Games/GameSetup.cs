namespace Doelloos.Domain.Games;

public enum SetupError
{
    NoPlayers,
    TooFewPlayers,
    TooManyPlayers,
    EmptyName,
    DuplicateName
}

public static class GameSetup
{
    public const int MaxPlayers = 5;

    public static IReadOnlyList<SetupError> Validate(IReadOnlyList<string> playerNames, int minPlayers)
    {
        var errors = new List<SetupError>();

        if (playerNames.Count == 0)
            errors.Add(SetupError.NoPlayers);
        else if (playerNames.Count < minPlayers)
            errors.Add(SetupError.TooFewPlayers);

        if (playerNames.Count > MaxPlayers)
            errors.Add(SetupError.TooManyPlayers);

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var hasEmptyName = false;
        var hasDuplicateName = false;

        foreach (var playerName in playerNames)
        {
            if (string.IsNullOrWhiteSpace(playerName))
            {
                hasEmptyName = true;
                continue;
            }

            if (!seen.Add(playerName.Trim()))
                hasDuplicateName = true;
        }

        if (hasEmptyName) errors.Add(SetupError.EmptyName);
        if (hasDuplicateName) errors.Add(SetupError.DuplicateName);

        return errors;
    }
}