using Content.Shared._Pinwheel.Light;
using Robust.Shared.Audio.Systems;

namespace Content.Server._Pinwheel.Light;

/// <inhertidoc/>
public sealed partial class ServerLightFixtureSystem : LightFixtureSystem
{
    [Dependency] private SharedAudioSystem _audio = default!;

    protected override void UpdateLightGlow(Entity<LightFixtureComponent> ent)
    {
        base.UpdateLightGlow(ent);

        if (ent.Comp.StatusGlowing)
            _audio.PlayPvs(
                ent.Comp.SoundGlow,
                ent,
                ent.Comp.SoundGlow.Params);
    }
}
