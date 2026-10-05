using Content.Shared.Random.Helpers;
using Content.Shared.Tag;
using Robust.Shared.Audio.Systems;
using Robust.Shared.GameObjects;
using Robust.Shared.Network; // FUCK
using Robust.Shared.Prototypes;
using Robust.Shared.Timing;
using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.SpatialInflection;

/// <summary>
/// Listens for <see cref="InflectionParticleComponent"> collisions
/// Collapses if received in the right order, otherwise blows the fuck up
/// </summary>
/// <remarks>
/// This has SO many bandaids. everywhere.
/// <remarks>
public abstract partial class InflectionLocusSystem : EntitySystem
{
    [Dependency] private SharedAudioSystem _audio = default!;
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private INetManager _net = default!;
    [Dependency] private IGameTiming _timing = default!;

    public override void Update(float frameTime)
    {
        base.Update(frameTime);


        var query = EntityQueryEnumerator<InflectionLocusComponent>();
        while (query.MoveNext(out var uid, out var comp))
        { // i hate this
            var time = _timing.CurTime; // cache it so we don't re-read it

            if ((time >= comp.CriticalStart)
                && (comp.State == LocusState.Alive))
                StartCritical((uid, comp));

            if ((time >= comp.AnimationEnd)
                && (comp.State == LocusState.Critical))
                EndCritical((uid, comp));

            if ((time >= comp.AnimationEnd)
                && (comp.State == LocusState.Collapse))
                EndCollapse((uid, comp));
        }
    }

    private void StartCollapse(Entity<InflectionLocusComponent> ent)
    {
        if (ent.Comp.State != LocusState.Alive)
            return;

        ent.Comp.AnimationEnd = _timing.CurTime + ent.Comp.AnimationLength;
        ent.Comp.State = LocusState.Collapse;
        _appearance.SetData(ent.Owner, LocusVisualLayers.Collapse, true);

        if (_net.IsServer) // i hate that we need this to not double the sound on clients
            _audio.PlayPvs(ent.Comp.SoundCollapse, ent); // PlayPredicted with null user doesn't work. i've tried
    }

    private void EndCollapse(Entity<InflectionLocusComponent> ent)
    {
        var ev = new InflectionCollapsedEvent();
        RaiseLocalEvent(ent.Owner, ref ev);
    }

    private void StartCritical(Entity<InflectionLocusComponent> ent)
    { // i hate that these are so copy-pasted
        if (ent.Comp.State != LocusState.Alive)
            return;

        ent.Comp.AnimationEnd = _timing.CurTime + ent.Comp.AnimationLength;
        ent.Comp.State = LocusState.Critical;
        _appearance.SetData(ent.Owner, LocusVisualLayers.Critical, true);

        if (_net.IsServer)
            _audio.PlayPvs(ent.Comp.SoundCritical, ent);
    }

    private void EndCritical(Entity<InflectionLocusComponent> ent)
    {
        var ev = new InflectionCriticalEvent();
        RaiseLocalEvent(ent.Owner, ref ev);
    }

    private void ParticleCheck(
        Entity<InflectionLocusComponent> ent,
        ProtoId<TagPrototype> type)
    {
        if (ent.Comp.State != LocusState.Alive)
            return;

        if (!ent.Comp.ParticleTypes.Contains(type))
        {
            Log.Warning($"{ToPrettyString(ent)} hit with inflection particle of invalid type.");
            return;
        }

        if (ent.Comp.ParticleList[ent.Comp.ParticleComplete] == type)
            ent.Comp.ParticleComplete++; // look ma i'm a real programmer
        else
            ent.Comp.ParticleComplete = 0;

        DirtyField(ent.AsNullable(), nameof(ent.Comp.ParticleComplete));

        if (ent.Comp.ParticleComplete == ent.Comp.ParticleTotal)
            StartCollapse(ent);
    }

    [SubscribeLocalEvent]
    private void OnMapInit(
        Entity<InflectionLocusComponent> ent,
        ref MapInitEvent args)
    { // this whole method is fucked
        var rand = SharedRandomExtensions.PredictedRandom(
            _timing, GetNetEntity(ent)); // TODO: this is not fucking predicted whatsoever
            // so we're relying on networking to bulldoze the client values

        var rTime = rand.Next(ent.Comp.CriticalMin, ent.Comp.CriticalMax);
        ent.Comp.CriticalStart = _timing.CurTime + rTime; // TODO: this doesn't happen on clients for some reason

        for (int i = 0; i < ent.Comp.ParticleTotal; i++)
        {
            var r = rand.Next(ent.Comp.ParticleTypes.Count);
            ent.Comp.ParticleList.Add(ent.Comp.ParticleTypes[r]);
        }

        Dirty(ent); // we probably want to dirty this whether or not it's predicted? but i rather it be predicted

        _audio.PlayPredicted(ent.Comp.SoundSpawn, ent, null);
    }

    [SubscribeLocalEvent]
    private void OnAffected(
        Entity<InflectionLocusComponent> ent,
        ref InflectionAffectedEvent args)
    {
        if (ent.Comp.State != LocusState.Alive)
            return;

        ParticleCheck(ent, args.Type);
        DirtyField(ent.AsNullable(), nameof(ent.Comp.State));
    }

    [SubscribeLocalEvent]
    private void OnCollapsed(
        Entity<InflectionLocusComponent> ent,
        ref InflectionCollapsedEvent args)
    { // TODO: this is never predicted, see AffectedEvent remarks
        QueueDel(ent.Owner);
    }
}

/// <summary>
/// Raised by <see cref="InflectionParticleSystem"/> on a locus when hit by an anomalous particle
/// </summary>
/// <remarks>
/// only raised on server because it's handled by the projectile
/// TODO: figure out a way to handle it elsewhere/predictively
/// </remarks>
[ByRefEvent]
public readonly record struct InflectionAffectedEvent(ProtoId<TagPrototype> Type);

/// <summary>
/// Raised on a locus when it finishes collapsing
/// </summary>
[ByRefEvent]
public readonly record struct InflectionCollapsedEvent();

/// <summary>
/// Raised on a locus when it goes supercritical, handled by individual effects
/// </summary>
[ByRefEvent]
public readonly record struct InflectionCriticalEvent();
