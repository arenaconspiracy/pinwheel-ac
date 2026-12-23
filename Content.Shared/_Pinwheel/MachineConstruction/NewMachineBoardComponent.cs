using Content.Shared.Stacks;
using Content.Shared.Tag;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>Maps frame types to target machines, and defines construction parts.</summary>
/// <seealso cref="NewMachineFrameComponent"/>
[RegisterComponent]
public sealed partial class NewMachineBoardComponent : Component
{
    /// <summary>Map of frame variants to resulting machine entities</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<TagPrototype>,
        EntProtoId> FrameTypes = new();

    /// <summary>Parts & amount required for construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        PartDefinition,
        int> Parts = new();
}

[DataDefinition, Serializable]
public partial struct PartDefinition
{
    [DataField(required: true)]
    public ProtoId<StackPrototype> StackFilter;

    [DataField(required: true)]
    public ProtoId<TagPrototype> TagFilter;

    [DataField(required: true)]
    public EntProtoId DefaultPrototype;

    [DataField]
    public LocId? ExamineName;
}

/*
[DataDefinition, Serializable]
public partial struct GenericPartInfo
{ // TODO: can we solve this somehow else?
    [DataField(required: true)]
    public int Amount;

    [DataField(required: true)]
    public EntProtoId DefaultPrototype;

    [DataField]
    public LocId? ExamineName;
}
*/
