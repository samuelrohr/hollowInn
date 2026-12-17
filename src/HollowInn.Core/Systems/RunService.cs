using HollowInn.Core.Domain;
using HollowInn.Core.State;

namespace HollowInn.Core.Systems;

/// <summary>
/// Rules for one night in the asylum: entering, picking things up, getting caught and coming home.
/// </summary>
public sealed class RunService(GameState state)
{
    /// <summary>Raised when the player enters the asylum.</summary>
    public event Action? RunStarted;

    /// <summary>Raised when the Orderly catches the player, with the items they dropped.</summary>
    public event Action<IReadOnlyList<InventoryEntry>>? PlayerCaught;

    /// <summary>Raised when the player gets back to the inn safely, with the items brought home.</summary>
    public event Action<IReadOnlyList<InventoryEntry>>? RunEnded;

    public void StartRun()
    {
        state.RequirePhase(GamePhase.Inn, "start a run");
        state.EnterPhase(GamePhase.Asylum);
        RunStarted?.Invoke();
    }

    /// <summary>Puts an item in what the player carries. It is only safe once brought home.</summary>
    public void PickUp(Item item, int count = 1)
    {
        state.RequirePhase(GamePhase.Asylum, "pick up items");
        state.Inventory.Add(item, count);
    }

    /// <summary>Reads a document. Its clue goes on the case board at once and is never lost.</summary>
    /// <returns>True if the clue is new.</returns>
    public bool FindClue(Clue clue)
    {
        state.RequirePhase(GamePhase.Asylum, "find clues");
        return state.CaseBoard.AddClue(clue);
    }

    /// <summary>The player was caught: drop everything carried this run and wake up at the inn.</summary>
    public void Caught()
    {
        state.RequirePhase(GamePhase.Asylum, "get caught");
        var dropped = state.Inventory.Clear();
        state.EnterPhase(GamePhase.Inn);
        PlayerCaught?.Invoke(dropped);
    }

    /// <summary>The player left the asylum safely: everything carried goes into the pantry.</summary>
    public void ReturnToInn()
    {
        state.RequirePhase(GamePhase.Asylum, "return to the inn");
        var broughtBack = state.Inventory.Clear();
        foreach (var entry in broughtBack)
            state.Pantry.Add(entry.Item, entry.Count);

        state.EnterPhase(GamePhase.Inn);
        RunEnded?.Invoke(broughtBack);
    }
}
