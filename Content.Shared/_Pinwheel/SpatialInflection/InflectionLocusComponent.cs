using Content.Shared.Tag;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
using System.Numerics;

namespace Content.Shared._Pinwheel.SpatialInflection;

/// <summary>
/// Listens for <see cref="InflectionParticleComponent"> collisions
/// Collapses if received in the right order, otherwise blows the fuck up
/// </summary>
[RegisterComponent, NetworkedComponent]
[AutoGenerateComponentState(fieldDeltas: true)]
public sealed partial class InflectionLocusComponent : Component
{
    /// <summary>
    /// End of the current animation
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    [AutoNetworkedField]
    public TimeSpan AnimationEnd = TimeSpan.Zero;
    
    /// <summary>
    /// Length of the collapse & critical animations
    /// </summary>
    /// <remarks>
    /// This COULD be split into separate collapse & critical lengths
    /// and it USED TO BE. but i do NOT want to deal with all that shit
    /// </remarks>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan AnimationLength = TimeSpan.FromSeconds(10);

    /// <summary>
    /// When should the locus go critical
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    [AutoNetworkedField]
    public TimeSpan CriticalStart = TimeSpan.Zero;

    /// <summary>
    /// Maximum delay from spawn to criticality
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public TimeSpan CriticalMax = TimeSpan.FromMinutes(15);

    /// <summary>
    /// Minimum delay from spawn to criticality
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public TimeSpan CriticalMin = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Which step of the <see cref="ParticleList"> is the locus at
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    [AutoNetworkedField]
    public int ParticleComplete = 0;

    /// <summary>
    /// List of particle types that need to be received in the right order to collapse
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    [AutoNetworkedField]
    public List<ProtoId<TagPrototype>> ParticleList
        = new List<ProtoId<TagPrototype>>();

    /// <summary>
    /// The amount of steps <see cref="ParticleList"> should have
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public int ParticleTotal = 6;

    /// <summary>
    /// List of possible particle types that can be added to <see cref="ParticleList">
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public List<ProtoId<TagPrototype>> ParticleTypes
        = new List<ProtoId<TagPrototype>> {
            "ParticleDelta",
            "ParticleEpsilon",
            "ParticleSigma",
            "ParticleZeta"
        };

    /// <summary>
    /// Sprite scale to move to while collapsing
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public Vector2 ScaleCollapse = new (0.4f, 0.4f);

    /// <summary>
    /// Sprite scale to move to while going critical
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public Vector2 ScaleCritical = new (0.6f, 1.8f);

    /// <summary>
    /// Lifestage of the locus
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    [AutoNetworkedField]
    public LocusState State = LocusState.Alive;

    /// <summary>
    /// Sound played during collapse
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public SoundSpecifier? SoundCollapse;

    /// <summary>
    /// Sound played during criticality
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public SoundSpecifier? SoundCritical;

    /// <summary>
    /// Sound played at mapinit
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public SoundSpecifier? SoundSpawn;
}

[Serializable, NetSerializable]
public enum LocusState : byte
{
    Alive,
    Collapse,
    Critical,
}

[Serializable, NetSerializable]
public enum LocusVisualLayers : byte
{
    Base,
    Collapse,
    Critical,
}

[Serializable, NetSerializable]
public enum LocusVisuals : byte
{
    Base,
    Collapse,
    Critical,
}
