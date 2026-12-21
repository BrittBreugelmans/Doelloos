namespace Doelloos.Domain.Darts;

public readonly record struct Dart
{
    public const int BullSegment = 25;

    private Dart(int segment, Multiplier multiplier)
    {
        Segment = segment;
        Multiplier = multiplier;
    }

    public int Segment { get; }
    public Multiplier Multiplier { get; }

    public int Value => Segment * (int)Multiplier;
    public bool IsDouble => Multiplier == Multiplier.Double;

    public static Dart Miss { get; } = new(0, Multiplier.Single);
    public static Dart OuterBull { get; } = new(BullSegment, Multiplier.Single);
    public static Dart InnerBull { get; } = new(BullSegment, Multiplier.Double);

    public static Dart Single(int segment) => new(CheckSegment(segment), Multiplier.Single);
    public static Dart Double(int segment) => new(CheckSegment(segment), Multiplier.Double);
    public static Dart Triple(int segment) => new(CheckSegment(segment), Multiplier.Triple);

    public static bool TryCreate(int segment, Multiplier multiplier, out Dart? dart)
    {
        if (!Enum.IsDefined(multiplier))
        {
            dart = null;
            return false;
        }

        var isValid = (segment >= 1 && segment <= 20) || (segment == BullSegment && multiplier != Multiplier.Triple) ||
                      (segment == 0 && multiplier == Multiplier.Single);

        if (!isValid)
        {
            dart = null;
            return false;
        }

        dart = new(segment, multiplier);
        return true;
    }

    private static int CheckSegment(int segment)
    {
        if (segment is >= 1 and <= 20) return segment;
        throw new ArgumentOutOfRangeException(nameof(segment), segment, "Segment must be between 1 and 20");
    }
}