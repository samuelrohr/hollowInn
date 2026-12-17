namespace HollowInn.Core.Domain;

/// <summary>
/// A connection between two clues on the case board. The order does not matter:
/// linking A to B is the same as linking B to A, so the constructor stores the pair sorted.
/// </summary>
public readonly record struct ClueLink
{
    public ClueId First { get; }
    public ClueId Second { get; }

    public ClueLink(ClueId a, ClueId b)
    {
        if (a == b)
            throw new ArgumentException($"A clue cannot be linked to itself ({a}).");

        // Sort so (a, b) and (b, a) produce the same value; record equality then just works.
        (First, Second) = string.CompareOrdinal(a.Value, b.Value) <= 0 ? (a, b) : (b, a);
    }

    public bool Involves(ClueId id) => First == id || Second == id;

    public override string ToString() => $"{First} <-> {Second}";
}
