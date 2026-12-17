namespace HollowInn.Core.Domain;

/// <summary>A piece of evidence on the case board: a document found in the asylum or a guest's rumor.</summary>
public sealed record Clue(ClueId Id, string Title, string Text);
