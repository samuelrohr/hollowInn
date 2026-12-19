using HollowInn.Core.State;
using HollowInn.Core.Systems;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests.Systems;

public class RunServiceTests
{
    private readonly GameState _state = new();
    private readonly RunService _run;

    public RunServiceTests() => _run = new RunService(_state);

    [Fact]
    public void A_new_game_starts_at_the_inn()
    {
        Assert.Equal(GamePhase.Inn, _state.Phase);
    }

    [Fact]
    public void Starting_a_run_moves_the_player_to_the_asylum()
    {
        var phases = new List<GamePhase>();
        _state.PhaseChanged += phases.Add;

        _run.StartRun();

        Assert.Equal(GamePhase.Asylum, _state.Phase);
        Assert.Equal([GamePhase.Asylum], phases);
    }

    [Fact]
    public void Picked_up_items_go_into_what_the_player_carries()
    {
        _run.StartRun();

        _run.PickUp(WardA.PaleMushroom);

        Assert.Equal(1, _state.Inventory.Count(WardA.PaleMushroom.Id));
        Assert.Empty(_state.Pantry.Entries);
    }

    [Fact]
    public void Found_documents_go_straight_onto_the_case_board()
    {
        _run.StartRun();

        var isNew = _run.FindClue(WardA.NameTag);

        Assert.True(isNew);
        Assert.True(_state.CaseBoard.HasClue(WardA.NameTag.Id));
    }

    [Fact]
    public void Getting_caught_drops_carried_items_and_keeps_clues()
    {
        _run.StartRun();
        _run.PickUp(WardA.PaleMushroom, 2);
        _run.FindClue(WardA.NameTag);
        IReadOnlyList<InventoryEntry>? dropped = null;
        _run.PlayerCaught += items => dropped = items;

        _run.Caught();

        Assert.Equal(GamePhase.Inn, _state.Phase);
        Assert.Empty(_state.Inventory.Entries);
        Assert.Empty(_state.Pantry.Entries);
        Assert.True(_state.CaseBoard.HasClue(WardA.NameTag.Id));
        Assert.Equal([new InventoryEntry(WardA.PaleMushroom, 2)], dropped);
    }

    [Fact]
    public void State_is_already_updated_when_the_caught_event_fires()
    {
        // Convention across Core: change all state first, raise events last, so a listener
        // (for example a scene router) never sees a half-applied rule.
        _run.StartRun();
        _run.PickUp(WardA.PaleMushroom);
        GamePhase? phaseSeen = null;
        _run.PlayerCaught += _ => phaseSeen = _state.Phase;

        _run.Caught();

        Assert.Equal(GamePhase.Inn, phaseSeen);
    }

    [Fact]
    public void Returning_safely_moves_supplies_into_the_pantry_and_keeps_key_items()
    {
        _state.Pantry.Add(WardA.PaleMushroom);
        _run.StartRun();
        _run.PickUp(WardA.PaleMushroom, 2);
        _run.PickUp(WardA.OfficeKey);
        IReadOnlyList<InventoryEntry>? broughtBack = null;
        _run.RunEnded += items => broughtBack = items;

        _run.ReturnToInn();

        Assert.Equal(GamePhase.Inn, _state.Phase);
        Assert.Equal([new InventoryEntry(WardA.OfficeKey, 1)], _state.Inventory.Entries);
        Assert.Equal([new InventoryEntry(WardA.PaleMushroom, 3)], _state.Pantry.Entries);
        Assert.Equal([new InventoryEntry(WardA.PaleMushroom, 2)], broughtBack);
    }

    [Fact]
    public void A_key_item_brought_out_safely_is_still_carried_the_next_night()
    {
        _run.StartRun();
        _run.PickUp(WardA.OfficeKey);
        _run.ReturnToInn();

        _run.StartRun();

        Assert.True(_state.Inventory.Contains(WardA.OfficeKey.Id));
    }

    [Fact]
    public void Getting_caught_also_loses_key_items()
    {
        _run.StartRun();
        _run.PickUp(WardA.OfficeKey);

        _run.Caught();

        Assert.Empty(_state.Inventory.Entries);
    }

    [Fact]
    public void Run_actions_outside_the_asylum_are_a_programming_error()
    {
        // At the inn: no picking up, no getting caught, no returning.
        Assert.Throws<InvalidOperationException>(() => _run.PickUp(WardA.PaleMushroom));
        Assert.Throws<InvalidOperationException>(() => _run.FindClue(WardA.NameTag));
        Assert.Throws<InvalidOperationException>(() => _run.Caught());
        Assert.Throws<InvalidOperationException>(() => _run.ReturnToInn());

        _run.StartRun();
        Assert.Throws<InvalidOperationException>(() => _run.StartRun());
    }
}
