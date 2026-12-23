using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>Defines the board & frame this entity should decay into when destroyed.</summary>
/// <seealso cref="NewMachineBoardComponent"/>
/// <seealso cref="NewMachineFrameComponent"/>
[RegisterComponent]
public sealed partial class MachineDestructionComponent : Component
{
    [DataField(required: true)]
    public EntProtoId DestructionBoard;

    [DataField(required: true)]
    public EntProtoId DestructionFrame;
}
