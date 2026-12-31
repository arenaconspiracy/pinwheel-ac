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
        var meta = MetaData(ent);

        if (meta.EntityPaused || TerminatingOrDeleted(ent, meta))
            return;

        if (ent.Comp.StatusDestroyed)
            return;

        ent.Comp.StatusGlowing = args.Powered && ent.Comp.StatusEnabled;
        DirtyField(ent.AsNullable(), nameof(ent.Comp.StatusGlowing));

        UpdateLightGlow(ent);
    }

    // TODO: read properties on container insert

    // TODO: break bulb on damage

    // TODO: bulb insertion, removal

    // TODO: light replacer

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

        // LightSystem API dirties the light w/ each call but there's not really a way around it
        _light.SetColor(ent.Owner,
            (ent.Comp.BulbColor * ent.Comp.FactorColor), light);
        _light.SetEnergy(ent.Owner,
            (ent.Comp.BulbEnergy * ent.Comp.FactorEnergy), light);
        _light.SetRadius(ent.Owner,
            (ent.Comp.BulbRadius * ent.Comp.FactorRadius), light);
    }

    protected virtual void ReadBulbProperties(
        Entity<LightFixtureComponent> ent,
        NewLightBulbComponent bulb)
    { // we check != every time so we don't dirty redundantly
        if (ent.Comp.BulbColor != bulb.LightColor)
        {
            ent.Comp.BulbColor = bulb.LightColor;
            DirtyField(ent.AsNullable(), nameof(ent.Comp.BulbColor));
        }

        if (ent.Comp.BulbEnergy != bulb.LightEnergy)
        {
            ent.Comp.BulbEnergy = bulb.LightEnergy;
            DirtyField(ent.AsNullable(), nameof(ent.Comp.BulbEnergy));
        }

        if (ent.Comp.BulbRadius != bulb.LightRadius)
        {
            ent.Comp.BulbRadius = bulb.LightRadius;
            DirtyField(ent.AsNullable(), nameof(ent.Comp.BulbRadius));
        }
    }

    private void ReadFromContainer(
        Entity<LightFixtureComponent> ent)
    {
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
