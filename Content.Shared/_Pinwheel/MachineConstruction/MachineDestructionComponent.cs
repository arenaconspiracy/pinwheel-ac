using Content.Shared.Tools;
using Robust.Shared.Audio;
using Robust.Shared.Containers;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.MachineConstruction;

/// <summary>
/// Defines destruction behaviors for constructed machines,
/// as well as handles deconstruction.
/// </summary>
/// <seealso cref="NewMachineBoardComponent"/>
/// <seealso cref="NewMachineFrameComponent"/>
[RegisterComponent]
public sealed partial class MachineDestructionComponent : MachineContainersComponent
{
    /// <summary>Board this machine is constructed from, and will decay into.</summary>
    [DataField("board", required: true)]
    public EntProtoId UsedBoard;

    /// <summary>Frame this machine is constructed from, and will decay into.</summary>
    [DataField("frame", required: true)]
    public EntProtoId UsedFrame;

    /// <summary>Sound played on destruction.</summary>
    /// <remarks>There's no decon sound because the tool sound fills that role.</remarks>
    [DataField]
    public SoundSpecifier SoundDestroy;

    /// <summary>Tool quality used for deconstruction.</summary>
    /// <remarks>Should not match quality for closing the wirepanel.</remarks>
    [DataField]
    public ProtoId<ToolQualityPrototype> DeconstructTool = "Prying";

    /// <summary>DoAfter length for deconstruction.</summary>
    [DataField]
    public TimeSpan DeconstructTime = TimeSpan.FromSeconds(4);
}
