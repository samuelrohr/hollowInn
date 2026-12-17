using HollowInn.Core.Domain;
using HollowInn.Core.State;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests.State;

public class CaseBoardTests
{
    [Fact]
    public void Adding_a_clue_puts_it_on_the_board_once()
    {
        var board = new CaseBoard();

        var firstTime = board.AddClue(WardA.NameTag);
        var secondTime = board.AddClue(WardA.NameTag);

        Assert.True(firstTime);
        Assert.False(secondTime);
        Assert.Single(board.Clues);
        Assert.True(board.HasClue(WardA.NameTag.Id));
    }

    [Fact]
    public void ClueAdded_is_raised_only_for_new_clues()
    {
        var board = new CaseBoard();
        var added = new List<Clue>();
        board.ClueAdded += added.Add;

        board.AddClue(WardA.NameTag);
        board.AddClue(WardA.NameTag);

        Assert.Equal([WardA.NameTag], added);
    }

    [Fact]
    public void A_confirmed_link_is_remembered_in_either_order()
    {
        var board = new CaseBoard();

        board.ConfirmLink(new ClueLink(WardA.NameTag.Id, WardA.PatientFile.Id));

        Assert.True(board.HasLink(new ClueLink(WardA.PatientFile.Id, WardA.NameTag.Id)));
        Assert.Single(board.ConfirmedLinks);
    }

    [Fact]
    public void ClueLink_is_equal_regardless_of_order()
    {
        var a = new ClueLink(WardA.NameTag.Id, WardA.PatientFile.Id);
        var b = new ClueLink(WardA.PatientFile.Id, WardA.NameTag.Id);

        Assert.Equal(a, b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
    }

    [Fact]
    public void A_clue_cannot_link_to_itself()
    {
        Assert.Throws<ArgumentException>(() => new ClueLink(WardA.NameTag.Id, WardA.NameTag.Id));
    }
}
