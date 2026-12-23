using Content.Shared.Stacks;
using Content.Shared.Tag;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.Machine;

[RegisterComponent]
public sealed partial class NewMachineBoardComponent : Component
{
    ///<summary>Map of frame variants to resulting machine entities</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<TagPrototype>,
        EntProtoId> FrameTypes = new();

    /// <summary>Material stacks required as parts for construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<StackPrototype>,
        int> PartsStacks = new();

    /// <summary>Tags required as parts for construction.</summary>
    /// <remarks>As in <see cref="TagComponent"/></remarks>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<TagPrototype>,
        GenericPartInfo> PartsTags = new();

    /// <summary>Components required as parts for construction.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        string,
        GenericPartInfo> PartsComponents = new();
}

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
