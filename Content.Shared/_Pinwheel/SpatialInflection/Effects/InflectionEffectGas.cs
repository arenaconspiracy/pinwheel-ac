using Content.Shared.Atmos;
using Content.Shared._Pinwheel.SpatialInflection;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.SpatialInflection.Effects;

[RegisterComponent]
public sealed partial class InflectionEffectGasComponent : Component
{
    [DataField]
    public GasMixture Gas = new();

    [DataField]
    public EntProtoId? ProjectileProto = null;

    [DataField]
    public int ProjectileCount = 6;
}

public abstract partial class InflectionEffectGasSystem : EntitySystem
{
    protected virtual void SharedCritical(
        Entity<InflectionEffectGasComponent> ent)
    {
        PredictedQueueDel(ent.Owner);
    }
}
