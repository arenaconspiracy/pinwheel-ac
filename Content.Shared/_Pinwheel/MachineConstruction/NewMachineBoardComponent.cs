using Content.Shared.Stacks;
using Content.Shared.Tag;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>Maps frame types to target machines, and defines construction parts.</summary>
/// <seealso cref="NewMachineFrameComponent"/>
/// <code>
/// - type: entity
///   components:
///   - type: NewMachineBoard
///     frameTypes: { FrameFloor: MachineLatheCargo }
///     partsRequired:
///       Manip: # the name of the key is arbitrary
///         stackFilter: Manipulator
///         defaultEntity: MicroManipulatorStockPart
///         amount: 5
///       Steel:
///         stackFilter: Steel
///         defaultEntity: SheetSteel1
///         amount: 5
/// </code>
/// <code>
/// - type: entity
///   components:
///   - type: NewMachineBoard
///     frameTypes:
///       FrameFloor: MachineIntercomFloor
///       FrameTable: MachineIntercomTable
///       FrameWall:  MachineIntercomWall
///     partsRequired:
///       CableLv:
///         stackFilter: Cable
///         amount: 2
///         defaultEntity: CableApcStack1
/// </code>
[RegisterComponent]
public sealed partial class NewMachineBoardComponent : Component
{
    /// <summary>Map of frame variants to resulting machine entities</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        ProtoId<TagPrototype>,
        EntProtoId> FrameTypes = new();

    /// <summary>Parts required for construction.</summary>
    [DataField(required: true)]
    [ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<
        string,
        PartDefinition> PartsRequired = new();
}

[DataDefinition, Serializable]
public partial struct PartDefinition
{
    [DataField]
    public ProtoId<StackPrototype>? StackFilter;

    [DataField]
    public ProtoId<TagPrototype>? TagFilter;

    [DataField(required: true)]
    public EntProtoId DefaultEntity = default!;

    [DataField(required: true)]
    public int Amount;

    [DataField]
    public LocId? ExamineName;
}
