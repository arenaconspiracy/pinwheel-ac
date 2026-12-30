using Content.Shared._Pinwheel.Light;
using Robust.Client.GameObjects;
using Robust.Client.Graphics;
using Robust.Shared.Prototypes;

namespace Content.Client._Pinwheel.Light;

/// <inhertidoc/>
public sealed partial class ClientLightFixtureSystem : LightFixtureSystem
{
    [Dependency] private SpriteSystem _sprite = default!;

    private static readonly ProtoId<ShaderPrototype>? UnshadedShader = "unshaded";

    protected override void UpdateLightGlow(
        Entity<LightFixtureComponent> ent)
    {
        base.UpdateLightGlow(ent);

        var data = new PrototypeLayerData
        { // TODO: this doesn't work
            Shader = ent.Comp.StatusGlowing ? "" : UnshadedShader,
        };

        _sprite.LayerSetData(ent.Owner, LightFixtureVisuals.Bulb, data);
    }

    protected override void UpdateLightProperties(
        Entity<LightFixtureComponent> ent)
    {
        base.UpdateLightProperties(ent);

        _sprite.LayerSetColor(ent.Owner, LightFixtureVisuals.Bulb,
            (ent.Comp.BulbColor * ent.Comp.FactorColor));
    }
}
