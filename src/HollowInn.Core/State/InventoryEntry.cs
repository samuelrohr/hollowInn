using HollowInn.Core.Domain;

namespace HollowInn.Core.State;

/// <summary>A stack in an inventory: an item and how many of it.</summary>
public sealed record InventoryEntry(Item Item, int Count);
