namespace HollowInn.Core.Domain;

// Typed ids: tiny wrappers around a string so the compiler stops you from passing a clue id
// where an item id is expected. The string is the same id the content files (.tres) will use.

/// <summary>Identifies an <see cref="Item"/>, such as "pale_mushroom".</summary>
public readonly record struct ItemId(string Value)
{
    public override string ToString() => Value;
}

/// <summary>Identifies a <see cref="Clue"/>, such as "name_tag".</summary>
public readonly record struct ClueId(string Value)
{
    public override string ToString() => Value;
}

/// <summary>Identifies a <see cref="Guest"/>, such as "marta".</summary>
public readonly record struct GuestId(string Value)
{
    public override string ToString() => Value;
}
