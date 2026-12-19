using Content.Shared.Tag;
using Content.Shared.Power;
using Robust.Shared.Containers;
using Robust.Shared.GameObjects;
using Robust.Shared.Timing;

namespace Content.Shared._Pinwheel.Light;

public abstract partial class LightFixtureSystem : EntitySystem
{
    [Dependency] private SharedAppearanceSystem _appearance = default!;
    [Dependency] private SharedContainerSystem _container = default!;
    [Dependency] private SharedPointLightSystem _light = default!;
    [Dependency] private IGameTiming _timing = default!;

    [SubscribeLocalEvent]
    private void OnComponentInit(
        Entity<LightFixtureComponent> ent,
        ref ComponentInit args)
    {
        ent.Comp.LightContainer =
            _container.EnsureContainer<ContainerSlot>(ent, nameof(LightFixtureComponent));

        ReadFromContainer(ent);
        UpdateLightGlow(ent);
        UpdateLightProperties(ent);
    }

    [SubscribeLocalEvent]
    private void OnMapInit(
        Entity<LightFixtureComponent> ent,
        ref MapInitEvent args)
    {
        ReadFromContainer(ent);
        UpdateLightGlow(ent);
        UpdateLightProperties(ent);
    }

    // TODO: check powered state at mapinit

    [SubscribeLocalEvent]
    private void OnPowerChanged(
        Entity<LightFixtureComponent> ent,
        ref PowerChangedEvent args)
    {
        var metadata = MetaData(ent);

        if (metadata.EntityPaused || TerminatingOrDeleted(ent, metadata))
            return;

        if (ent.Comp.StatusDestroyed)
            return;

        ent.Comp.StatusGlowing = args.Powered && ent.Comp.StatusEnabled;
        Dirty(ent); // TODO: DirtyField StatusGlowing

        UpdateLightGlow(ent);
    }

    // TODO: read properties on container insert
    // TODO: device link handling for StatusEnabled

    protected virtual void UpdateLightGlow(Entity<LightFixtureComponent> ent)
    {
        _light.SetEnabled(ent.Owner, ent.Comp.StatusGlowing);
    }

    protected virtual void UpdateLightProperties(
        Entity<LightFixtureComponent> ent)
    {
        if (_timing.ApplyingState)
            return;

        if (!_light.TryGetLight(ent.Owner, out var light))
            return;

        _light.SetColor(ent.Owner,
            (ent.Comp.BulbColor * ent.Comp.FactorColor), light);
        _light.SetEnergy(ent.Owner,
            (ent.Comp.BulbEnergy * ent.Comp.FactorEnergy), light);
        _light.SetRadius(ent.Owner,
            (ent.Comp.BulbRadius * ent.Comp.FactorRadius), light);

        Dirty(ent.Owner, light);
    }

    protected virtual void ReadBulbProperties(
        Entity<LightFixtureComponent> ent,
        NewLightBulbComponent bulb)
    {
        ent.Comp.BulbColor = bulb.LightColor;
        ent.Comp.BulbEnergy = bulb.LightEnergy;
        ent.Comp.BulbRadius = bulb.LightRadius;

        Dirty(ent); // TODO: this should only dirty the bulb fields
    }

    private void ReadFromContainer(
        Entity<LightFixtureComponent> ent)
    { // i hate this method
        if (ent.Comp.LightContainer is null
            || ent.Comp.LightContainer.ContainedEntity is null)
            return;

        if (!TryComp(
                ent.Comp.LightContainer.ContainedEntity,
                out NewLightBulbComponent? bulb))
            return;

        ReadBulbProperties(ent, bulb);
    }
}
