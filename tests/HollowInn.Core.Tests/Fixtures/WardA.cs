using HollowInn.Core.Domain;

namespace HollowInn.Core.Tests.Fixtures;

/// <summary>
/// The content of the first-version mystery, "Who walks Ward A?", written as plain C#.
/// In the game this content will come from Godot Resource files (.tres) mapped with ToDomain()
/// (build plan step 5). Tests build it here so Core can be exercised without the engine.
/// </summary>
public static class WardA
{
    // Items
    public static readonly Item PaleMushroom = new(new ItemId("pale_mushroom"), "Pale mushroom");
    public static readonly Item OfficeKey = new(new ItemId("office_key"), "Records office key", ItemKind.KeyItem);
    public static readonly Item MushroomStew = new(new ItemId("mushroom_stew"), "Mushroom stew");

    // Recipe: two pale mushrooms make one mushroom stew.
    public static readonly Recipe MushroomStewRecipe = new(
        "Mushroom stew",
        [new RecipeIngredient(PaleMushroom.Id, 2)],
        MushroomStew);

    // Clues
    public static readonly Clue NameTag = new(
        new ClueId("name_tag"), "Torn name tag", "A staff name tag, torn. Only the letter \"E.\" is left.");

    public static readonly Clue PatientFile = new(
        new ClueId("patient_file"), "Patient file", "Elias. Assigned ward duties. Never discharged.");

    public static readonly Clue MartasRumor = new(
        new ClueId("martas_rumor"), "Marta's rumor",
        "One patient helped the staff so long he started wearing their uniform.");

    // Guest
    public static readonly Guest Marta = new(new GuestId("marta"), "Marta", MushroomStewRecipe, MartasRumor);

    // The mystery: the tag's "E." is Elias from the file, and the file's patient is the one from the rumor.
    public static readonly Mystery WhoWalksWardA = new(
        "Who walks Ward A?",
        [new ClueLink(NameTag.Id, PatientFile.Id), new ClueLink(PatientFile.Id, MartasRumor.Id)],
        "The Orderly is Elias, a patient who still makes his rounds.");
}
