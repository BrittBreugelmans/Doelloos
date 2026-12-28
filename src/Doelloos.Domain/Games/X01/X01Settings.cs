namespace Doelloos.Domain.Games.X01;

public sealed record X01Settings(int StartScore, bool DoubleOut)
{
    public int StartScore { get; } = StartScore is 501 or 301
        ? StartScore
        : throw new ArgumentOutOfRangeException(nameof(StartScore), StartScore, "Start score must be 501 or 301");
}