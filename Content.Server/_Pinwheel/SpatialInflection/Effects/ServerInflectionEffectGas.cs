using Content.Shared.Atmos;
using Content.Server.Atmos.EntitySystems;
using Content.Shared._Pinwheel.SpatialInflection;
using Content.Shared._Pinwheel.SpatialInflection.Effects;
using Robust.Shared.Map.Components;

namespace Content.Server._Pinwheel.SpatialInflection.Effects;

/// <inheritdoc />
public sealed partial class ServerInflectionEffectGasSystem : InflectionEffectGasSystem
{
    [Dependency] private AtmosphereSystem _atmos = default!;

    private void ReleaseGas(Entity<InflectionEffectGasComponent> ent)
    {
    var xform = Transform(ent);

    if (!TryComp<MapGridComponent>(xform.GridUid, out var grid))
        return;

    var localpos = xform.Coordinates.Position;

    var mixture = _atmos.GetTileMixture((ent.Owner, xform), true);
    if (mixture != null)
        _atmos.MergeTileMixture(ent.Owner, ent.Comp.Gas, true);
    }

    [SubscribeLocalEvent]
    public void OnCritical(
        Entity<InflectionEffectGasComponent> ent,
        ref InflectionCriticalEvent args)
    {
        ReleaseGas(ent);
        SharedCritical(ent);
    }
}
