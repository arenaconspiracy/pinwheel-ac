using Content.Shared.Tag;
using Content.Shared._Pinwheel.SpatialInflection;
using Content.Shared._Pinwheel.SpatialInflection.Equipment;
using Robust.Client.UserInterface;
using Robust.Shared.Prototypes;

namespace Content.Client._Pinwheel.SpatialInflection.Ui;

public sealed class InflectionEmitterBoundUserInterface(EntityUid owner, Enum uiKey) : BoundUserInterface(owner, uiKey)
{
    [ViewVariables]
    private InflectionEmitterDisplay? _display;

    /// <inheritdoc />
    protected override void Open()
    {
        base.Open();

        _display = this.CreateWindow<InflectionEmitterDisplay>();

        _display.OnParticleAppend += type => SendPredictedMessage(
            new InflectionEmitterParticleMessage(type));
        _display.OnFireAttempt += () => SendPredictedMessage(
            new InflectionEmitterFireMessage());
    }
}
