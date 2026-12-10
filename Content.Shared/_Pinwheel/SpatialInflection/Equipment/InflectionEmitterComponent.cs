using Content.Shared.Tag;
using Robust.Shared.Audio;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.SpatialInflection.Equipment;

/// <summary>
/// Machine used to fire projectiles in a specific order
/// </summary>
[RegisterComponent]
public sealed partial class InflectionEmitterComponent : Component
{
    /// <summary>
    /// Is this emitter currently firing
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public bool Firing = false;

    /// <summary>
    /// Map of tags to projectile entities
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<ProtoId<TagPrototype>, EntProtoId> ProjectileTypes = new();

    /// <summary>
    /// Queue of projectiles to fire in order
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public List<ProtoId<TagPrototype>> ParticleQueue = new();

    /// <summary>
    /// Minimum & maximum number of particles this emitter accepts
    /// Minimum controls when it's allowed to fire
    /// Maximum limits how many can be queued
    /// </summary>
    /// <remarks>
    /// The queue's max length isn't controled via List<T>.Capacity
    /// because you can't override that from ymlserialized entity prototypes
    /// </remarks>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public Vector2i QueueBounds = new Vector2i(6, 10);

    /// <summary>
    /// When to fire the next projectile
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public TimeSpan? FireNext;

    /// <summary>
    /// Delay between firing projectiles
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public TimeSpan FireDelay = TimeSpan.FromSeconds(1.5);

    /// <summary>
    /// Sound played by the particle selection buttons
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public SoundSpecifier? SoundButtonAppend;

    /// <summary>
    /// Sound played by the fire button succeeding
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public SoundSpecifier? SoundButtonConfirm;

    /// <summary>
    /// Sound played by the fire button failing
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public SoundSpecifier? SoundButtonDeny;
}

[Serializable, NetSerializable]
public enum InflectionEmitterUiKey : byte
{
    Key
}

[Serializable, NetSerializable]
public class InflectionEmitterFireMessage : BoundUserInterfaceMessage
{
    [NonSerialized]
    public EntityUid User;
    public NetEntity EmitterUid;

    [NonSerialized]
    public EntityUid Actor;
}

[Serializable, NetSerializable]
public class InflectionEmitterParticleMessage : BoundUserInterfaceMessage
{
    [NonSerialized]
    public EntityUid User;
    public NetEntity EmitterUid;
    public ProtoId<TagPrototype> Type;

    [NonSerialized]
    public EntityUid Actor;

    public InflectionEmitterParticleMessage(ProtoId<TagPrototype> type)
    {
        Type = type;
    }
}
