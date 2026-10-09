using Content.Shared.Atmos;
using Content.Shared.Explosion.EntitySystems;
using Content.Shared._Pinwheel.SpatialInflection;
using Robust.Shared.Prototypes;

namespace Content.Shared._Pinwheel.SpatialInflection.Effects;

[RegisterComponent]
public sealed partial class InflectionEffectGasComponent : Component
{
    /// <summary>
    /// Gas mixture to merge with tile when going critical
    /// </summary>
    [DataField]
    public GasMixture Gas = new();
}

/// <summary>
/// Spawns a gas mixture and explosion when receiving <see cref="InflectionCriticalEvent">
/// </summary>
/// <remarks>
/// Relies on <see cref="ExplosiveComponent"> to delete locus, instead of bespoke deletion logic
/// </remarks>
public abstract partial class InflectionEffectGasSystem : EntitySystem
{
    [Dependency] private SharedExplosionSystem _explosion = default!;

    protected virtual void SharedCritical(
        Entity<InflectionEffectGasComponent> ent)
    {
        _explosion.TriggerExplosive(ent.Owner);
    }
}
