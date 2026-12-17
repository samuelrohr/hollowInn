namespace HollowInn.Core.Domain;

/// <summary>
/// The question the case board answers. The mystery is solved once every link in
/// <see cref="RequiredLinks"/> has been confirmed on the board.
/// </summary>
public sealed record Mystery(string Question, IReadOnlyList<ClueLink> RequiredLinks, string Answer);
