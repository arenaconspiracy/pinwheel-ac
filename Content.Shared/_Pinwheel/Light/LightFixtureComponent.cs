using Content.Shared.Whitelist;
using Robust.Shared.Containers;
using Robust.Shared.GameStates;
using Robust.Shared.Serialization;
using System.Numerics;

namespace Content.Shared._Pinwheel.Light;

/// <summary>
/// Controls <see cref="PointLightComponent"/> based on power and status
/// Attenuates properties from <see cref="NewLightBulbComponent"/>
/// </summary>
[RegisterComponent, NetworkedComponent]
[AutoGenerateComponentState(fieldDeltas: true)]
[AutoGenerateComponentPause]
[Access(typeof(LightFixtureSystem))]
public sealed partial class LightFixtureComponent : Component
{
    ///<summary>Is this fixture broken.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public bool StatusDestroyed = false;

    ///<summary>Is this fixture enabled e.g. by a light switch.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadWrite)]
    public bool StatusEnabled = true;

    ///<summary>Is this fixture meant to be glowing.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public bool StatusGlowing = false;

    ///<summary>Container holding the light bulb.</summary>
    public ContainerSlot? LightContainer;

    /// <summary>Length of DoAfter for removing bulbs by hand.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public TimeSpan BulbRemoveTime = TimeSpan.FromSeconds(2);

    /// <summary>Offset for bulbs ejected by light replacers.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Vector2 BulbReplaceOffset = Vector2.Zero;

    /// <summary>Whitelist for bulbs fitting this fixture.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadOnly)]
    public EntityWhitelist BulbWhitelist = new();

    /// <summary>Value last read from held bulb.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public Color BulbColor = Color.White;

    /// <summary>Value last read from held bulb.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public float BulbEnergy = 1f;

    /// <summary>Value last read from held bulb.</summary>
    [DataField, AutoNetworkedField]
    [ViewVariables(VVAccess.ReadOnly)]
    public float BulbRadius = 1f;

    /// <summary>Constant modifier on this fixture.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public Color FactorColor = Color.White;

    /// <summary>Constant modifier on this fixture.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public float FactorEnergy = 1f;

    /// <summary>Constant modifier on this fixture.</summary>
    [DataField]
    [ViewVariables(VVAccess.ReadWrite)]
    public float FactorRadius = 1f;
}

[Serializable, NetSerializable]
public enum LightFixtureVisuals
{
    Base,
    Bulb
}
