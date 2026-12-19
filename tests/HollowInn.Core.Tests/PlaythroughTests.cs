using HollowInn.Core.State;
using HollowInn.Core.Systems;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests;

/// <summary>
/// Build plan step 2's check: the whole first-version mystery, played start to finish with no
/// graphics. Each line is what a Godot node will do later when the player presses a key or walks
/// into something; here the test calls the same Core methods directly.
/// </summary>
public class PlaythroughTests
{
    [Fact]
    public void Who_walks_Ward_A_can_be_played_from_first_order_to_the_ending()
    {
        var game = new GameSession(WardA.WhoWalksWardA);
        var events = RecordEvents(game);

        // Evening, inn: Marta orders mushroom stew, but the pantry has no mushrooms.
        Assert.Equal(CookResult.MissingIngredients, game.Cooking.Cook(WardA.MushroomStewRecipe));
        Assert.Equal(ServeResult.DishNotReady, game.Guests.Serve(WardA.Marta));

        // Night 1, asylum: find the name tag, grab mushrooms and the key... and get caught.
        game.Run.StartRun();
        game.Run.FindClue(WardA.NameTag);
        game.Run.PickUp(WardA.PaleMushroom, 2);
        game.Run.PickUp(WardA.OfficeKey);
        game.Run.Caught();

        // Back at the inn: carried items are gone, the clue is kept.
        Assert.Equal(GamePhase.Inn, game.State.Phase);
        Assert.Empty(game.State.Inventory.Entries);
        Assert.Empty(game.State.Pantry.Entries);
        Assert.True(game.State.CaseBoard.HasClue(WardA.NameTag.Id));

        // Night 2, asylum: mushrooms, key, the patient file in the records office; get out safely.
        game.Run.StartRun();
        game.Run.PickUp(WardA.PaleMushroom, 2);
        game.Run.PickUp(WardA.OfficeKey);
        game.Run.FindClue(WardA.PatientFile);
        game.Run.ReturnToInn();
        Assert.Equal(2, game.State.Pantry.Count(WardA.PaleMushroom.Id));
        Assert.True(game.State.Inventory.Contains(WardA.OfficeKey.Id)); // a key item stays with the player

        // Inn: cook the stew and serve Marta; her rumor becomes the third clue.
        Assert.Equal(CookResult.Cooked, game.Cooking.Cook(WardA.MushroomStewRecipe));
        Assert.Equal(ServeResult.Served, game.Guests.Serve(WardA.Marta));
        Assert.Equal(3, game.State.CaseBoard.Clues.Count);

        // Dawn, case board: one wrong guess, then the two links that answer the question.
        Assert.Equal(LinkResult.Wrong, game.CaseBoard.Link(WardA.NameTag.Id, WardA.MartasRumor.Id));
        Assert.Equal(LinkResult.Confirmed, game.CaseBoard.Link(WardA.NameTag.Id, WardA.PatientFile.Id));
        Assert.Equal(LinkResult.Confirmed, game.CaseBoard.Link(WardA.PatientFile.Id, WardA.MartasRumor.Id));

        // Ending.
        Assert.True(game.CaseBoard.IsSolved);
        Assert.Equal(GamePhase.Ended, game.State.Phase);

        // The events are what views will react to. Reading them in order tells the story.
        Assert.Equal(
        [
            "phase: Asylum",
            "clue: Torn name tag",
            "phase: Inn",
            "caught, dropped 2 stacks",
            "phase: Asylum",
            "clue: Patient file",
            "phase: Inn",
            "back home with 1 stacks",
            "cooked: Mushroom stew",
            "clue: Marta's rumor",
            "served: Marta",
            "linked: name_tag <-> patient_file",
            "linked: martas_rumor <-> patient_file",
            "phase: Ended",
            "solved: The Orderly is Elias, a patient who still makes his rounds.",
        ], events);
    }

    /// <summary>Subscribes to every Core event a view would care about and logs it as text.</summary>
    private static List<string> RecordEvents(GameSession game)
    {
        var log = new List<string>();
        game.State.PhaseChanged += phase => log.Add($"phase: {phase}");
        game.State.CaseBoard.ClueAdded += clue => log.Add($"clue: {clue.Title}");
        game.Run.PlayerCaught += dropped => log.Add($"caught, dropped {dropped.Count} stacks");
        game.Run.RunEnded += broughtBack => log.Add($"back home with {broughtBack.Count} stacks");
        game.Cooking.DishCooked += recipe => log.Add($"cooked: {recipe.Name}");
        game.Guests.GuestServed += guest => log.Add($"served: {guest.Name}");
        game.CaseBoard.LinkConfirmed += link => log.Add($"linked: {link}");
        game.CaseBoard.MysterySolved += mystery => log.Add($"solved: {mystery.Answer}");
        return log;
    }
}
