using Content.Shared.Physics;
using Content.Shared._Pinwheel.SpatialInflection;
using Robust.Shared.GameObjects;
using Robust.Shared.Map;
using Robust.Shared.Map.Components;
using Robust.Shared.Map.Enumerators;
using Robust.Shared.Physics;
using Robust.Shared.Physics.Components;
using Robust.Shared.Physics.Dynamics;
using Robust.Shared.Prototypes;
using System.Linq;
using System.Numerics;

namespace Content.Shared._Pinwheel.SpatialInflection.Effects;

[RegisterComponent]
public sealed partial class InflectionEffectShadowComponent : Component
{
    /// <summary>
    /// Entity prototype to spawn
    /// </summary>
    [DataField]
    public EntProtoId Spawn = "ShadowKudzuWeak";

    /// <summary>
    /// Radius, in tiles, to fill in
    /// </summary>
    [DataField]
    public int Radius = 4;
}

/// <summary>
/// Floods nearby space with given EntProto and removes self when receiving <see cref="InflectionCriticalEvent"/>
/// </summary>
public sealed partial class InflectionEffectShadowSystem : EntitySystem
{
    [Dependency] private SharedMapSystem _map = default!;
    [Dependency] private SharedTransformSystem _xform = default!;
    [Dependency] private EntityQuery<PhysicsComponent> _phys = default!;

    [SubscribeLocalEvent]
    private void OnCritical(
        Entity<InflectionEffectShadowComponent> ent,
        ref InflectionCriticalEvent args)
    { // TODO: this mispredicts really badly, visible to the naked eye
        var xform = Transform(ent.Owner);
        if (!TryComp(xform.GridUid, out MapGridComponent? grid))
            return;

        var worldPos = _xform.GetWorldPosition(ent.Owner);

        var tileRefs = _map.GetTilesIntersecting(
                xform.GridUid.Value,
                grid,
                new Box2(worldPos + new Vector2(-ent.Comp.Radius), worldPos + new Vector2(ent.Comp.Radius)))
            .ToList();

        if (tileRefs.Count == 0)
            return;

        foreach (var tile in tileRefs)
        {
            var anchored = _map.GetAnchoredEntities((xform.GridUid.Value, grid), tile.GridIndices);
            var valid = true;
            foreach (var overlap in new List<EntityUid>(anchored))
            {
                if (!_phys.TryGetComponent(overlap, out var body))
                    continue;

                if (body.BodyType != BodyType.Static ||
                    !body.Hard ||
                    (body.CollisionLayer & (int) CollisionGroup.Impassable) == 0)
                    continue;

                valid = false;
            }

            if (valid)
                PredictedSpawnAtPosition(ent.Comp.Spawn, _map.ToCenterCoordinates(tile, grid));
        }

        // TODO: collapse end sound, to substitute explosion sound in other effects
        QueueDel(ent.Owner);
    }
}
