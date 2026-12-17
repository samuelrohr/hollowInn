using HollowInn.Core.Domain;

namespace HollowInn.Core.Tests.Domain;

public class GameInfoTests
{
    [Fact]
    public void Welcome_greets_the_guest_by_name()
    {
        var message = GameInfo.Welcome("Marta");

        Assert.Equal("Welcome to The Hollow Inn, Marta. The stew is warm.", message);
    }
}
