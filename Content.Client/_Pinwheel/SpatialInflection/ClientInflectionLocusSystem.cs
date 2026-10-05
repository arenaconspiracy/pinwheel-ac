using Content.Shared._Pinwheel.SpatialInflection;
using Robust.Client.GameObjects;
using Robust.Shared.Maths;
using Robust.Shared.Timing;
using System.Numerics;

namespace Content.Client._Pinwheel.SpatialInflection;

/// <inheritdoc/>
public sealed partial class ClientInflectionLocusSystem : InflectionLocusSystem
{
    [Dependency] private SpriteSystem _sprite = default!;
    [Dependency] private IGameTiming _timing = default!;

    public override void Update(float frameTime)
    { // TODO: make this lerp to collapse scale somehow
        base.Update(frameTime);

        var query = EntityQueryEnumerator<InflectionLocusComponent, SpriteComponent>();

        while (query.MoveNext(out var uid, out var locus, out var sprite))
        {
            if (locus.State == LocusState.Alive)
                return;

            var completion = 1f - (float) (
                (locus.CriticalEnd - _timing.CurTime)
                / locus.CriticalLength);

            var scale = new Vector2(
                MathHelper.Lerp(1f, locus.ScaleCritical.X, completion),
                MathHelper.Lerp(1f, locus.ScaleCritical.Y, completion));
            _sprite.SetScale((uid, sprite), scale);
        }
    }
}
