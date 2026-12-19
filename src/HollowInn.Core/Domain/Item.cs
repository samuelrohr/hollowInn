namespace HollowInn.Core.Domain;

/// <summary>What happens to an item when the player gets back to the inn safely.</summary>
public enum ItemKind
{
    /// <summary>Useful at the inn, such as an ingredient or a dish. Goes into the pantry.</summary>
    Supply,

    /// <summary>Useful in the asylum, such as a key. Stays with the player for the next night.</summary>
    KeyItem,
}

/// <summary>
/// Something the player can carry or store: an ingredient, a key or a cooked dish.
/// A definition (content), not a counter; how many you have lives in <see cref="State.Inventory"/>.
/// </summary>
public sealed record Item(ItemId Id, string Name, ItemKind Kind = ItemKind.Supply);
