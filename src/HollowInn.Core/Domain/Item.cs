namespace HollowInn.Core.Domain;

/// <summary>
/// Something the player can carry or store: an ingredient, a key or a cooked dish.
/// A definition (content), not a counter; how many you have lives in <see cref="State.Inventory"/>.
/// </summary>
public sealed record Item(ItemId Id, string Name);
