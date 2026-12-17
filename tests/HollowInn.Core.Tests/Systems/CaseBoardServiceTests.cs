using HollowInn.Core.Domain;
using HollowInn.Core.State;
using HollowInn.Core.Systems;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests.Systems;

public class CaseBoardServiceTests
{
    private readonly GameState _state = new();
    private readonly CaseBoardService _board;

    public CaseBoardServiceTests() => _board = new CaseBoardService(_state, WardA.WhoWalksWardA);

    private void FindAllClues()
    {
        _state.CaseBoard.AddClue(WardA.NameTag);
        _state.CaseBoard.AddClue(WardA.PatientFile);
        _state.CaseBoard.AddClue(WardA.MartasRumor);
    }

    [Fact]
    public void A_correct_link_is_confirmed_on_the_board()
    {
        FindAllClues();
        var confirmed = new List<ClueLink>();
        _board.LinkConfirmed += confirmed.Add;

        var result = _board.Link(WardA.PatientFile.Id, WardA.NameTag.Id);

        Assert.Equal(LinkResult.Confirmed, result);
        Assert.Single(confirmed);
        Assert.True(_state.CaseBoard.HasLink(new ClueLink(WardA.NameTag.Id, WardA.PatientFile.Id)));
    }

    [Fact]
    public void A_wrong_link_is_rejected_and_not_recorded()
    {
        FindAllClues();

        var result = _board.Link(WardA.NameTag.Id, WardA.MartasRumor.Id);

        Assert.Equal(LinkResult.Wrong, result);
        Assert.Empty(_state.CaseBoard.ConfirmedLinks);
    }

    [Fact]
    public void Clues_must_be_found_before_they_can_be_linked()
    {
        _state.CaseBoard.AddClue(WardA.NameTag);

        var result = _board.Link(WardA.NameTag.Id, WardA.PatientFile.Id);

        Assert.Equal(LinkResult.ClueNotFound, result);
    }

    [Fact]
    public void Linking_the_same_pair_twice_reports_it_was_already_confirmed()
    {
        FindAllClues();
        _board.Link(WardA.NameTag.Id, WardA.PatientFile.Id);

        var result = _board.Link(WardA.NameTag.Id, WardA.PatientFile.Id);

        Assert.Equal(LinkResult.AlreadyConfirmed, result);
    }

    [Fact]
    public void Confirming_every_required_link_solves_the_mystery_and_ends_the_game()
    {
        FindAllClues();
        Mystery? solved = null;
        _board.MysterySolved += m => solved = m;

        _board.Link(WardA.NameTag.Id, WardA.PatientFile.Id);
        Assert.False(_board.IsSolved);

        _board.Link(WardA.PatientFile.Id, WardA.MartasRumor.Id);

        Assert.True(_board.IsSolved);
        Assert.Equal(WardA.WhoWalksWardA, solved);
        Assert.Equal(GamePhase.Ended, _state.Phase);
    }
}
