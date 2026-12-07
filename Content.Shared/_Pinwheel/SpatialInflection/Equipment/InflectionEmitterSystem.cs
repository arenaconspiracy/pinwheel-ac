using Content.Shared.Tag;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared._Pinwheel.SpatialInflection.Equipment;

public sealed partial class InflectionEmitterSystem : EntitySystem
{
    [Dependency] private IGameTiming _timing = default!;

    [SubscribeLocalEvent]
    private void OnFireUiMessage(
        Entity<InflectionEmitterComponent> ent,
        ref InflectionEmitterFireMessage args)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        Log.Info($"{ToPrettyString(ent)} received fire message");
    }

    [SubscribeLocalEvent]
    private void OnParticleUiMessage(
        Entity<InflectionEmitterComponent> ent,
        ref InflectionEmitterParticleMessage args)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        Log.Info($"{ToPrettyString(ent)} received particle message {args.type}");
    }
}
