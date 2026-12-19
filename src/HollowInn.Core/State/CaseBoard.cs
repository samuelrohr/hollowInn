using HollowInn.Core.Domain;

namespace HollowInn.Core.State;

/// <summary>
/// The clues the player has found and the links they have confirmed between them.
/// Holds state only; whether a link is correct is decided by <see cref="Systems.CaseBoardService"/>.
/// Clues are never lost, not even when the player is caught.
/// </summary>
public sealed class CaseBoard
{
    private readonly List<Clue> _clues = [];
    private readonly HashSet<ClueLink> _confirmedLinks = [];

    /// <summary>Raised when a clue is added for the first time.</summary>
    public event Action<Clue>? ClueAdded;

    public IReadOnlyList<Clue> Clues => _clues;

    public IReadOnlyCollection<ClueLink> ConfirmedLinks => _confirmedLinks;

    public bool HasClue(ClueId id) => _clues.Exists(c => c.Id == id);

    public bool HasLink(ClueLink link) => _confirmedLinks.Contains(link);

    /// <summary>Adds the clue if it is new. Returns false if it was already on the board.</summary>
    internal bool AddClue(Clue clue)
    {
        if (HasClue(clue.Id))
            return false;

        _clues.Add(clue);
        ClueAdded?.Invoke(clue);
        return true;
    }

    /// <summary>Records a link that the rules have already judged correct.</summary>
    internal bool ConfirmLink(ClueLink link) => _confirmedLinks.Add(link);
}
