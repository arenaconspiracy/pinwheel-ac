using Content.Shared._Pinwheel.SpatialInflection;
using Content.Shared._Pinwheel.SpatialInflection.Effects;

namespace Content.Client._Pinwheel.SpatialInflection.Effects;

/// <inheritdoc />
public sealed partial class ContentInflectionEffectGasSystem : InflectionEffectGasSystem
{
    [SubscribeLocalEvent]
    public void OnCritical(
        Entity<InflectionEffectGasComponent> ent,
        ref InflectionCriticalEvent args)
    {
        SharedCritical(ent);
    }
}
