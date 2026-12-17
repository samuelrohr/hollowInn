using HollowInn.Core.Domain;
using HollowInn.Core.State;

namespace HollowInn.Core.Systems;

/// <summary>Outcome of <see cref="CaseBoardService.Link"/>.</summary>
public enum LinkResult
{
    Confirmed,
    AlreadyConfirmed,
    Wrong,
    ClueNotFound,
}

/// <summary>
/// Rules for the case board: the player picks two clues, and this decides whether they belong
/// together. Confirming every link the mystery needs solves it and ends the game.
/// </summary>
public sealed class CaseBoardService(GameState state, Mystery mystery)
{
    /// <summary>Raised when the player links two clues correctly.</summary>
    public event Action<ClueLink>? LinkConfirmed;

    /// <summary>Raised once, when the last required link is confirmed.</summary>
    public event Action<Mystery>? MysterySolved;

    public bool IsSolved => mystery.RequiredLinks.All(state.CaseBoard.HasLink);

    public LinkResult Link(ClueId a, ClueId b)
    {
        state.RequirePhase(GamePhase.Inn, "link clues");

        if (!state.CaseBoard.HasClue(a) || !state.CaseBoard.HasClue(b))
            return LinkResult.ClueNotFound;

        var link = new ClueLink(a, b);
        if (state.CaseBoard.HasLink(link))
            return LinkResult.AlreadyConfirmed;

        if (!mystery.RequiredLinks.Contains(link))
            return LinkResult.Wrong;

        state.CaseBoard.ConfirmLink(link);
        LinkConfirmed?.Invoke(link);

        if (IsSolved)
        {
            state.EnterPhase(GamePhase.Ended);
            MysterySolved?.Invoke(mystery);
        }

        return LinkResult.Confirmed;
    }
}
