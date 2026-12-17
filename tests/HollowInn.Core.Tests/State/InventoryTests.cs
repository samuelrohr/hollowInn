using HollowInn.Core.State;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests.State;

public class InventoryTests
{
    [Fact]
    public void A_new_inventory_is_empty()
    {
        var inventory = new Inventory();

        Assert.Empty(inventory.Entries);
        Assert.Equal(0, inventory.Count(WardA.PaleMushroom.Id));
    }

    [Fact]
    public void Adding_the_same_item_twice_stacks_the_count()
    {
        var inventory = new Inventory();

        inventory.Add(WardA.PaleMushroom);
        inventory.Add(WardA.PaleMushroom);

        Assert.Equal(2, inventory.Count(WardA.PaleMushroom.Id));
        Assert.Single(inventory.Entries);
    }

    [Fact]
    public void Contains_checks_for_at_least_the_given_count()
    {
        var inventory = new Inventory();
        inventory.Add(WardA.PaleMushroom, 2);

        Assert.True(inventory.Contains(WardA.PaleMushroom.Id, 2));
        Assert.False(inventory.Contains(WardA.PaleMushroom.Id, 3));
        Assert.False(inventory.Contains(WardA.OfficeKey.Id));
    }

    [Fact]
    public void TryRemove_takes_items_when_there_are_enough()
    {
        var inventory = new Inventory();
        inventory.Add(WardA.PaleMushroom, 3);

        var removed = inventory.TryRemove(WardA.PaleMushroom.Id, 2);

        Assert.True(removed);
        Assert.Equal(1, inventory.Count(WardA.PaleMushroom.Id));
    }

    [Fact]
    public void TryRemove_changes_nothing_when_there_are_not_enough()
    {
        var inventory = new Inventory();
        inventory.Add(WardA.PaleMushroom);

        var removed = inventory.TryRemove(WardA.PaleMushroom.Id, 2);

        Assert.False(removed);
        Assert.Equal(1, inventory.Count(WardA.PaleMushroom.Id));
    }

    [Fact]
    public void Removing_the_last_one_drops_the_entry()
    {
        var inventory = new Inventory();
        inventory.Add(WardA.OfficeKey);

        inventory.TryRemove(WardA.OfficeKey.Id);

        Assert.Empty(inventory.Entries);
    }

    [Fact]
    public void Clear_empties_it_and_returns_what_was_inside()
    {
        var inventory = new Inventory();
        inventory.Add(WardA.PaleMushroom, 2);
        inventory.Add(WardA.OfficeKey);

        var dropped = inventory.Clear();

        Assert.Empty(inventory.Entries);
        Assert.Equal(2, dropped.Count);
        Assert.Contains(new InventoryEntry(WardA.PaleMushroom, 2), dropped);
    }

    [Fact]
    public void Changed_is_raised_on_every_change_but_not_on_a_failed_remove()
    {
        var inventory = new Inventory();
        var changes = 0;
        inventory.Changed += () => changes++;

        inventory.Add(WardA.PaleMushroom);            // 1
        inventory.TryRemove(WardA.PaleMushroom.Id);   // 2
        inventory.TryRemove(WardA.PaleMushroom.Id);   // fails: no change
        inventory.Add(WardA.OfficeKey);               // 3
        inventory.Clear();                            // 4

        Assert.Equal(4, changes);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Counts_must_be_positive(int count)
    {
        var inventory = new Inventory();

        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.Add(WardA.PaleMushroom, count));
        Assert.Throws<ArgumentOutOfRangeException>(() => inventory.TryRemove(WardA.PaleMushroom.Id, count));
    }
}
