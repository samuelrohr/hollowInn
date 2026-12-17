using HollowInn.Core.Domain;
using HollowInn.Core.State;

namespace HollowInn.Core.Systems;

/// <summary>Outcome of <see cref="CookingService.Cook"/>.</summary>
public enum CookResult
{
    Cooked,
    MissingIngredients,
}

/// <summary>Rules for cooking at the inn. Ingredients come from the pantry only.</summary>
public sealed class CookingService(GameState state)
{
    /// <summary>Raised after a dish is cooked and placed in the pantry.</summary>
    public event Action<Recipe>? DishCooked;

    /// <summary>True when the pantry holds every ingredient the recipe needs.</summary>
    public bool CanCook(Recipe recipe) =>
        recipe.Ingredients.All(i => state.Pantry.Contains(i.ItemId, i.Count));

    public CookResult Cook(Recipe recipe)
    {
        state.RequirePhase(GamePhase.Inn, "cook");

        // Check everything first so a failed cook never spends half the ingredients.
        if (!CanCook(recipe))
            return CookResult.MissingIngredients;

        foreach (var ingredient in recipe.Ingredients)
            state.Pantry.TryRemove(ingredient.ItemId, ingredient.Count);

        state.Pantry.Add(recipe.Result);
        DishCooked?.Invoke(recipe);
        return CookResult.Cooked;
    }
}
