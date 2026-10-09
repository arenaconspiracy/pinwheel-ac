using Content.Shared._Pinwheel.SpatialInflection;
using Robust.Client.GameObjects;
using Robust.Shared.Maths;
using Robust.Shared.Timing;
using System.Numerics;

namespace Content.Client._Pinwheel.SpatialInflection;

/// <inheritdoc />
public sealed partial class ClientInflectionLocusSystem : InflectionLocusSystem
{
    [Dependency] private SpriteSystem _sprite = default!;
    [Dependency] private IGameTiming _timing = default!;

    public override void Update(float frameTime)
    { // i might hate this even more than the shared loop
        base.Update(frameTime);

        var query = EntityQueryEnumerator<InflectionLocusComponent, SpriteComponent>();

        while (query.MoveNext(out var uid, out var locus, out var sprite))
        {
            if (locus.State == LocusState.Alive)
                return;

            var target = (locus.State == LocusState.Collapse) ?
                locus.ScaleCollapse :
                locus.ScaleCritical;

            var completion = 1f - (float) (
                (locus.AnimationEnd - _timing.CurTime)
                / locus.AnimationLength);

            var scale = new Vector2(
                MathHelper.Lerp(1f, target.X, completion),
                MathHelper.Lerp(1f, target.Y, completion));
            _sprite.SetScale((uid, sprite), scale);
        }
    }
}
