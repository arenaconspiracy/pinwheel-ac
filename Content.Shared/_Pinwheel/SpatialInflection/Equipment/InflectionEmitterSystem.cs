using Content.Shared.Tag;
using Robust.Shared.Audio.Systems;
using Robust.Shared.Network;
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;

namespace Content.Shared._Pinwheel.SpatialInflection.Equipment;

public sealed partial class InflectionEmitterSystem : EntitySystem
{
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private INetManager _net = default!;
    [Dependency] private IGameTiming _timing = default!;

    [SubscribeLocalEvent]
    private void OnFireUiMessage(
        Entity<InflectionEmitterComponent> ent,
        ref InflectionEmitterFireMessage args)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        var sound = false ?
            ent.Comp.SoundButtonConfirm :
            ent.Comp.SoundButtonDeny;

        if (_net.IsServer) // TODO: somehow get the UI button user for PlayPredicted
            _audio.PlayPvs(sound, ent);
    }

    [SubscribeLocalEvent]
    private void OnParticleUiMessage(
        Entity<InflectionEmitterComponent> ent,
        ref InflectionEmitterParticleMessage args)
    {
        if (!_timing.IsFirstTimePredicted)
            return;

        var sound = ParticleAppend(ent, args.Type) ?
            ent.Comp.SoundButtonAppend :
            ent.Comp.SoundButtonDeny;

        if (_net.IsServer) // TODO: somehow get the UI button user for PlayPredicted
            _audio.PlayPvs(sound, ent);
    }

    private bool ParticleAppend(
        Entity<InflectionEmitterComponent> ent,
        ProtoId<TagPrototype> type)
    {
        if (ent.Comp.ParticleQueue.Count
            >= ent.Comp.QueueBounds.Y)
            return false;

        ent.Comp.ParticleQueue.Add(type);

        return true;
    }
}
