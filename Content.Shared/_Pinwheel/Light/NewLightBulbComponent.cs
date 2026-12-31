using Robust.Shared.Serialization;

namespace Content.Shared._Pinwheel.Light;

/// <summary>
/// Holds a collection of properties transfered to a <see cref="PointLightComponent">
/// Modified by factors in <see cref="LightFixtureComponent">
/// </summary>
/// <remarks>
/// I can't remove the old LightBulbComponent while working so I have to compromise
/// </remarks>
[RegisterComponent]
public sealed partial class NewLightBulbComponent : Component
{
    /// <summary>Issues this bulb has.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public BulbIssue BulbState = BulbIssue.None;

    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public Color LightColor = Color.White;

    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public float LightEnergy = 1f;

    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public float LightRadius = 5f;
    
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public float PowerDraw = 60f; // TODO: not implemented
}

[Serializable]
public enum BulbIssue
{
    None,
    Broken,
    Burned // functionally identical to previous
}

[Serializable, NetSerializable]
public enum NewLightBulbVisuals
{
    Bulb,
}
