using Godot;
using HollowInn.Core.Domain;

namespace HollowInn.Game.Bootstrap;

/// <summary>
/// Entry scene for step 1. A thin adapter: it asks Core for a value and prints it.
/// Node classes must be partial so Godot's source generators can extend them.
/// </summary>
public partial class Main : Node
{
    public override void _Ready()
    {
        GD.Print(GameInfo.Welcome("Marta"));
    }
}
