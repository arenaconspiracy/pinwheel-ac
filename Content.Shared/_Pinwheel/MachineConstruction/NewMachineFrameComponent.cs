using Content.Shared.Stacks;
using Content.Shared.Tag;
using Content.Shared.Tools;
using Robust.Shared.Audio;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.MachineConstruction;

public abstract partial class MachineContainersComponent : Component
{
    [ViewVariables]
    public ContainerSlot ContainerBoard = default!;

    [ViewVariables]
    public Container ContainerParts = default!;

    [ViewVariables]
    public bool HasBoard => ContainerBoard.ContainedEntities.Count != 0;
}

/// <summary>Tracks construction parts for a contained <see cref="NewMachineBoardComponent"/>.</summary>
[RegisterComponent]
[NetworkedComponent, AutoGenerateComponentState(fieldDeltas: true)]
public sealed partial class NewMachineFrameComponent : MachineContainersComponent
{
    /// <summary>The machine variant this frame is used for.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<TagPrototype> FrameType = default!;

    /// <summary>The machine this frame will construct on completion, as read from the board.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public EntProtoId? TargetMachine;

    /// <summary>Tool quality used to cancel construction.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<ToolQualityPrototype> CancelTool;

    /// <summary>DoAfter length for cancelling construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan CancelTime = TimeSpan.FromSeconds(2);

    /// <summary>Tool quality used to complete construction.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<ToolQualityPrototype> CompleteTool;

    /// <summary>DoAfter length for completing construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan CompleteTime = TimeSpan.FromSeconds(4);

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

    /// <summary>Sound to play when insering the board.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public SoundSpecifier SoundInsertBoard;

    /// <summary>Sound to play when insering a part.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public SoundSpecifier SoundInsertPart;
    
}

[Serializable, NetSerializable]
public enum NewMachineFrameVisuals
{
    Body
}
