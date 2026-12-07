using Content.Shared.Tag;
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
    /// Dictionary of possible projectiles, by tag
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public Dictionary<ProtoId<TagPrototype>, EntProtoId> ProjectileTypes = new();

    /// <summary>
    /// Queue of projectiles to fire in order
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadOnly)]
    public List<ProtoId<TagPrototype>> ProjectileQueue = new();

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
    public ProtoId<TagPrototype> type;

    [NonSerialized]
    public EntityUid Actor;

    public InflectionEmitterParticleMessage(ProtoId<TagPrototype> Type)
    {
        type = Type;
    }
}
