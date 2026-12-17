using HollowInn.Core.Domain;
using HollowInn.Core.State;
using HollowInn.Core.Systems;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests.Systems;

public class CookingServiceTests
{
    private readonly GameState _state = new();
    private readonly CookingService _cooking;

    public CookingServiceTests() => _cooking = new CookingService(_state);

    [Fact]
    public void Cooking_spends_the_ingredients_and_puts_the_dish_in_the_pantry()
    {
        _state.Pantry.Add(WardA.PaleMushroom, 3);
        var cooked = new List<Recipe>();
        _cooking.DishCooked += cooked.Add;

        var result = _cooking.Cook(WardA.MushroomStewRecipe);

        Assert.Equal(CookResult.Cooked, result);
        Assert.Equal(1, _state.Pantry.Count(WardA.PaleMushroom.Id));
        Assert.Equal(1, _state.Pantry.Count(WardA.MushroomStew.Id));
        Assert.Equal([WardA.MushroomStewRecipe], cooked);
    }

    [Fact]
    public void Cooking_without_enough_ingredients_changes_nothing()
    {
        _state.Pantry.Add(WardA.PaleMushroom, 1);
        var cooked = 0;
        _cooking.DishCooked += _ => cooked++;

        var result = _cooking.Cook(WardA.MushroomStewRecipe);

        Assert.Equal(CookResult.MissingIngredients, result);
        Assert.Equal(1, _state.Pantry.Count(WardA.PaleMushroom.Id));
        Assert.Equal(0, _state.Pantry.Count(WardA.MushroomStew.Id));
        Assert.Equal(0, cooked);
    }

    [Fact]
    public void Ingredients_carried_in_the_bag_do_not_count_until_brought_home()
    {
        var run = new RunService(_state);
        run.StartRun();
        run.PickUp(WardA.PaleMushroom, 2);

        Assert.False(_cooking.CanCook(WardA.MushroomStewRecipe));
    }

    [Fact]
    public void A_recipe_needing_several_ingredients_spends_none_if_one_is_missing()
    {
        var herb = new Item(new ItemId("herb"), "Herb");
        var recipe = new Recipe(
            "Herb stew",
            [new RecipeIngredient(WardA.PaleMushroom.Id, 1), new RecipeIngredient(herb.Id, 1)],
            WardA.MushroomStew);
        _state.Pantry.Add(WardA.PaleMushroom);

        var result = _cooking.Cook(recipe);

        Assert.Equal(CookResult.MissingIngredients, result);
        Assert.Equal(1, _state.Pantry.Count(WardA.PaleMushroom.Id));
    }
}
