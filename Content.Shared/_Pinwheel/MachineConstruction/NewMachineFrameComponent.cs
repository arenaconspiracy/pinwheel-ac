using Content.Shared.Stacks;
using Content.Shared.Tag;
using Content.Shared.Tools;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.MachineConstruction;

///<summary>Tracks construction parts for a contained <see cref="NewMachineBoardComponent"/>.</summary>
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

    ///<summary>The machine variant this frame is used for.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<TagPrototype> FrameType = default!;

    ///<summary>Tool quality used to complete construction.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadWrite)]
    public ProtoId<ToolQualityPrototype>? CompleteTool;

    ///<summary>DoAfter length for completing construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan CompleteTime = TimeSpan.FromSeconds(2);

    /// <summary>Components required as parts for construction, as read from the board.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        string,
        GenericPartInfo> PartsComponents = new();

    
    /// <summary>Material stacks required as parts for construction, as read from the board.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<StackPrototype>,
        GenericPartInfo> PartsStacks = new();

    /// <summary>Tags required as parts for construction, as read from the board.</summary>
    /// <remarks>As in <see cref="TagComponent"/></remarks>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<TagPrototype>,
        GenericPartInfo> PartsTags = new();
}

[Serializable, NetSerializable]
public enum NewMachineFrameVisuals
{
    Body
}
