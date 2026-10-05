using Content.Shared.Emp;
using Content.Shared.Explosion.EntitySystems;
using Content.Shared._Pinwheel.SpatialInflection;
using Robust.Shared.Network;

namespace Content.Shared._Pinwheel.SpatialInflection.Effects;

[RegisterComponent]
public sealed partial class InflectionEffectElectricComponent : Component
{
    /// <summary>
    /// Duration of EMP disabling effect
    /// </summary>
    [DataField]
    public TimeSpan EmpDuration = TimeSpan.FromMinutes(3);

    /// <summary>
    /// Joules to drain from affected items in range via EMP
    /// </summary>
    /// <remarks>
    /// As of writing, APCs hold 50kJ, substations 2.5MJ
    /// </remarks>
    [DataField]
    public float EmpEnergy = 1000000; // 1 MJ (megajoule)

    /// <summary>
    /// Range, in tiles, of the EMP effect
    /// </summary>
    [DataField]
    public float EmpRange = 10f;
}

/// <summary>
/// Emits an EMP and explosion when receiving <see cref="InflectionCriticalEvent">
/// </summary>
/// <remarks>
/// Relies on <see cref="ExplosiveComponent"> to delete locus, instead of bespoke deletion logic
/// </remarks>
public sealed partial class InflectionEffectElectricSystem : EntitySystem
{
    [Dependency] private SharedEmpSystem _emp = default!;
    [Dependency] private SharedExplosionSystem _explosion = default!;
    [Dependency] private INetManager _net = default!;

    [SubscribeLocalEvent]
    private void OnCritical(
        Entity<InflectionEffectElectricComponent> ent,
        ref InflectionCriticalEvent args)
    {
        var xform = Transform(ent);

        _explosion.TriggerExplosive(ent.Owner);
        if (_net.IsServer) // awful bandaid for ~~EMP system's~~ RT's awful audio prediction
            _emp.EmpPulse(
               xform.Coordinates,
               ent.Comp.EmpRange,
               ent.Comp.EmpEnergy,
               ent.Comp.EmpDuration,
               predicted: false);
    }
}
