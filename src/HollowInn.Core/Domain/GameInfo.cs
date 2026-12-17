namespace HollowInn.Core.Domain;

/// <summary>
/// Placeholder for step 1: proves the Godot project can call plain C# in Core.
/// Only Main.cs uses it; remove it when Main.tscn is replaced by the grey room in step 3.
/// </summary>
public static class GameInfo
{
    public const string Title = "The Hollow Inn";

    public static string Welcome(string guestName) =>
        $"Welcome to {Title}, {guestName}. The stew is warm.";
}
