namespace HollowInn.Core.State;

/// <summary>
/// Where the player is in the day loop. Each phase allows different actions:
/// cooking, serving and the case board at the inn; picking up and hiding in the asylum.
/// </summary>
public enum GamePhase
{
    /// <summary>Evening and dawn: cook, serve guests, link clues on the case board.</summary>
    Inn,

    /// <summary>Night: explore Ward A, pick things up, avoid the Orderly.</summary>
    Asylum,

    /// <summary>The mystery is solved; only the ending scene remains.</summary>
    Ended,
}
