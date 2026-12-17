using HollowInn.Core.Domain;

namespace HollowInn.Core.State;

/// <summary>
/// A bag of item stacks. Used twice in <see cref="GameState"/>: what the player carries
/// during an asylum run, and the pantry at the inn.
/// </summary>
/// <remarks>
/// <see cref="Changed"/> is how views find out about changes: a Godot label subscribes to it in
/// <c>_Ready</c> and redraws, instead of polling the inventory every frame.
/// </remarks>
public sealed class Inventory
{
    // Insertion-ordered so a UI shows items in the order they were picked up.
    private readonly List<InventoryEntry> _entries = [];

    /// <summary>Raised after any successful change.</summary>
    public event Action? Changed;

    public IReadOnlyList<InventoryEntry> Entries => _entries;

    public int Count(ItemId id) => Find(id)?.Count ?? 0;

    public bool Contains(ItemId id, int count = 1) => Count(id) >= count;

    public void Add(Item item, int count = 1)
    {
        RequirePositive(count);

        var index = IndexOf(item.Id);
        if (index >= 0)
            _entries[index] = _entries[index] with { Count = _entries[index].Count + count };
        else
            _entries.Add(new InventoryEntry(item, count));

        Changed?.Invoke();
    }

    /// <summary>Removes <paramref name="count"/> items if there are enough; otherwise changes nothing.</summary>
    public bool TryRemove(ItemId id, int count = 1)
    {
        RequirePositive(count);

        var index = IndexOf(id);
        if (index < 0 || _entries[index].Count < count)
            return false;

        var remaining = _entries[index].Count - count;
        if (remaining == 0)
            _entries.RemoveAt(index);
        else
            _entries[index] = _entries[index] with { Count = remaining };

        Changed?.Invoke();
        return true;
    }

    /// <summary>Empties the inventory and returns what was in it.</summary>
    public IReadOnlyList<InventoryEntry> Clear()
    {
        var removed = _entries.ToList();
        _entries.Clear();
        Changed?.Invoke();
        return removed;
    }

    private InventoryEntry? Find(ItemId id)
    {
        var index = IndexOf(id);
        return index >= 0 ? _entries[index] : null;
    }

    // A linear scan is fine: the first version has a handful of items, not thousands.
    private int IndexOf(ItemId id) => _entries.FindIndex(e => e.Item.Id == id);

    private static void RequirePositive(int count)
    {
        if (count <= 0)
            throw new ArgumentOutOfRangeException(nameof(count), count, "Count must be positive.");
    }
}
