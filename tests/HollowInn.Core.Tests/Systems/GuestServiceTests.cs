using HollowInn.Core.Domain;
using HollowInn.Core.State;
using HollowInn.Core.Systems;
using HollowInn.Core.Tests.Fixtures;

namespace HollowInn.Core.Tests.Systems;

public class GuestServiceTests
{
    private readonly GameState _state = new();
    private readonly GuestService _guests;

    public GuestServiceTests() => _guests = new GuestService(_state);

    [Fact]
    public void Serving_the_ordered_dish_earns_the_guests_rumor()
    {
        _state.Pantry.Add(WardA.MushroomStew);
        var served = new List<Guest>();
        _guests.GuestServed += served.Add;

        var result = _guests.Serve(WardA.Marta);

        Assert.Equal(ServeResult.Served, result);
        Assert.Equal(0, _state.Pantry.Count(WardA.MushroomStew.Id));
        Assert.True(_state.HasServed(WardA.Marta.Id));
        Assert.True(_state.CaseBoard.HasClue(WardA.MartasRumor.Id));
        Assert.Equal([WardA.Marta], served);
    }

    [Fact]
    public void A_guest_cannot_be_served_before_the_dish_is_cooked()
    {
        var result = _guests.Serve(WardA.Marta);

        Assert.Equal(ServeResult.DishNotReady, result);
        Assert.False(_state.HasServed(WardA.Marta.Id));
        Assert.False(_state.CaseBoard.HasClue(WardA.MartasRumor.Id));
    }

    [Fact]
    public void A_guest_is_served_only_once()
    {
        _state.Pantry.Add(WardA.MushroomStew, 2);
        _guests.Serve(WardA.Marta);

        var result = _guests.Serve(WardA.Marta);

        Assert.Equal(ServeResult.AlreadyServed, result);
        Assert.Equal(1, _state.Pantry.Count(WardA.MushroomStew.Id));
    }
}
