namespace HollowInn.Core.Domain;

/// <summary>
/// A guest at the inn. They order one dish; serving it earns their <see cref="Rumor"/>,
/// which goes on the case board as a clue.
/// </summary>
public sealed record Guest(GuestId Id, string Name, Recipe Order, Clue Rumor);
