namespace HollowInn.Core.Domain;

/// <summary>One line of a recipe: which item and how many.</summary>
public sealed record RecipeIngredient(ItemId ItemId, int Count);

/// <summary>
/// Turns ingredients into a dish. Cooking spends <see cref="Ingredients"/> from the pantry
/// and puts one <see cref="Result"/> item in the pantry, ready to serve.
/// </summary>
/// <remarks>
/// Records compare lists by reference, so two recipes built separately with equal lists are not
/// equal. That is fine: content objects are created once and shared.
/// </remarks>
public sealed record Recipe(string Name, IReadOnlyList<RecipeIngredient> Ingredients, Item Result);
