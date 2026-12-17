using HollowInn.Core.Domain;
using HollowInn.Core.State;

namespace HollowInn.Core.Systems;

/// <summary>Outcome of <see cref="GuestService.Serve"/>.</summary>
public enum ServeResult
{
    Served,
    DishNotReady,
    AlreadyServed,
}

/// <summary>Rules for serving guests at the inn. A served guest shares a rumor, which becomes a clue.</summary>
public sealed class GuestService(GameState state)
{
    /// <summary>Raised after a guest is served; their rumor is already on the case board.</summary>
    public event Action<Guest>? GuestServed;

    public ServeResult Serve(Guest guest)
    {
        state.RequirePhase(GamePhase.Inn, "serve guests");

        if (state.HasServed(guest.Id))
            return ServeResult.AlreadyServed;

        if (!state.Pantry.TryRemove(guest.Order.Result.Id))
            return ServeResult.DishNotReady;

        state.MarkServed(guest.Id);
        state.CaseBoard.AddClue(guest.Rumor);
        GuestServed?.Invoke(guest);
        return ServeResult.Served;
    }
}
