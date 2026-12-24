using Content.Shared.Stacks;
using Content.Shared.Tag;
using Content.Shared.Tools;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>Tracks construction parts for a contained <see cref="NewMachineBoardComponent"/>.</summary>
[RegisterComponent]
[NetworkedComponent, AutoGenerateComponentState(fieldDeltas: true)]
public sealed partial class NewMachineFrameComponent : Component
{
    [ViewVariables]
    public ContainerSlot ContainerBoard = default!;

    [ViewVariables]
    public Container ContainerParts = default!;

    [ViewVariables]
    public bool HasBoard => ContainerBoard?.ContainedEntities.Count != 0;

    /// <summary>The machine variant this frame is used for.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<TagPrototype> FrameType = default!;

    /// <summary>Tool quality used to complete construction.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<ToolQualityPrototype>? CompleteTool;

    /// <summary>DoAfter length for completing construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan CompleteTime = TimeSpan.FromSeconds(2);

    /// <summary>Parts required for construction, as read from the board.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        string,
        PartDefinition> PartsRequired = new();

    /// <summary>Progress for required parts.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        string,
        int> PartsProgress = new();
}

[Serializable, NetSerializable]
public enum NewMachineFrameVisuals
{
    Body
}
