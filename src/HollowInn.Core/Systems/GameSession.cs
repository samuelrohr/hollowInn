using HollowInn.Core.Domain;
using HollowInn.Core.State;

namespace HollowInn.Core.Systems;

/// <summary>
/// One playthrough: the <see cref="GameState"/> plus the services that apply rules to it, wired once.
/// </summary>
/// <remarks>
/// This is what the <c>GameRoot</c> autoload will create in build plan step 5 and hand to nodes.
/// It keeps the wiring in Core, so tests and the game build the session the same way.
/// </remarks>
public sealed class GameSession
{
    public GameSession(Mystery mystery)
    {
        Mystery = mystery;
        State = new GameState();
        Run = new RunService(State);
        Cooking = new CookingService(State);
        Guests = new GuestService(State);
        CaseBoard = new CaseBoardService(State, mystery);
    }

    public Mystery Mystery { get; }
    public GameState State { get; }
    public RunService Run { get; }
    public CookingService Cooking { get; }
    public GuestService Guests { get; }
    public CaseBoardService CaseBoard { get; }
}
