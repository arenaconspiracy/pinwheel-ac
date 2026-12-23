using Content.Shared.Tag;
using Content.Shared.Tools;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.Machine;

[RegisterComponent]
public sealed partial class NewMachineFrameComponent : Component
{
    public ContainerSlot BoardContainer = default!;
    public Container MaterialContainer = default!;

    ///<summary>The machine variant this frame is used for.</summary>
    [ViewVariables]
    public bool HasBoard => BoardContainer?.ContainedEntities.Count != 0;

    ///<summary>The machine variant this frame is used for.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<TagPrototype>? FrameType;

    ///<summary>Tool quality used to complete construction.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<ToolQualityPrototype>? CompleteTool;

    ///<summary>DoAfter length for completing construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan CompleteTime = TimeSpan.FromSeconds(2);
}

[Serializable, NetSerializable]
public enum NewMachineFrameVisuals
{
    Body
}
