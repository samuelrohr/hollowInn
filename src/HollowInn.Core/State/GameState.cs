using HollowInn.Core.Domain;

namespace HollowInn.Core.State;

/// <summary>
/// The single source of truth for one playthrough: everything that would go in a save file.
/// </summary>
/// <remarks>
/// In Godot, scenes are loaded and freed all the time (inn, asylum, inn...). Anything stored on a
/// node dies with its scene, so the progress lives here instead, in one plain object that a
/// <c>GameRoot</c> autoload creates once (build plan step 5). Nodes read it and subscribe to its
/// events; only the services in <see cref="Systems"/> apply the game's rules to it.
/// </remarks>
public sealed class GameState
{
    private readonly HashSet<GuestId> _servedGuests = [];

    /// <summary>Raised when the phase changes, with the new phase.</summary>
    public event Action<GamePhase>? PhaseChanged;

    public GamePhase Phase { get; private set; } = GamePhase.Inn;

    /// <summary>
    /// What the player carries. All of it is lost when caught. On a safe return, supplies move to
    /// <see cref="Pantry"/> and key items stay here for the next night.
    /// </summary>
    public Inventory Inventory { get; } = new();

    /// <summary>What is stored safely at the inn: ingredients brought home and cooked dishes.</summary>
    public Inventory Pantry { get; } = new();

    /// <summary>Clues found and links confirmed. Never lost.</summary>
    public CaseBoard CaseBoard { get; } = new();

    public IReadOnlySet<GuestId> ServedGuests => _servedGuests;

    public bool HasServed(GuestId guest) => _servedGuests.Contains(guest);

    // The members below are internal: only the services in this assembly may change the phase or
    // mark guests served, so those changes always go through a rule.

    internal void EnterPhase(GamePhase phase)
    {
        if (Phase == phase)
            return;

        Phase = phase;
        PhaseChanged?.Invoke(phase);
    }

    internal bool MarkServed(GuestId guest) => _servedGuests.Add(guest);

    /// <summary>
    /// Guards an action that is only valid in one phase. Calling it in the wrong phase means a node
    /// offered an action it should not have (a bug), so this throws instead of returning a result.
    /// </summary>
    internal void RequirePhase(GamePhase required, string action)
    {
        if (Phase != required)
            throw new InvalidOperationException($"Cannot {action} during {Phase}; only during {required}.");
    }
}
