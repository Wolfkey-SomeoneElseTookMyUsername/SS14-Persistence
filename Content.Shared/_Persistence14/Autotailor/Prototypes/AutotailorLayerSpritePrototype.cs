using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Array;
using Robust.Shared.Utility;

namespace Content.Shared._Persistence14.Autotailor.Prototypes;

/// <summary>
/// This is a prototype for...
/// </summary>
[Prototype]
public sealed partial class AutotailorLayerSpritePrototype : IPrototype, IInheritingPrototype
{
    [ViewVariables]
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <inheritdoc/>
    [ParentDataField(typeof(AbstractPrototypeIdArraySerializer<AutotailorLayerSpritePrototype>))]
    public string[]? Parents { get; private set; }

    /// <inheritdoc />
    [NeverPushInheritance]
    [AbstractDataField]
    public bool Abstract { get; private set; }

    /// <summary>
    ///     Name displayed in the autotailor GUI.
    /// </summary>
    [DataField]
    public LocId? Name;

    /// <summary>
    ///     Short description displayed in the autotailor GUI.
    /// </summary>
    [DataField]
    public LocId? Description;

    /// <summary>
    ///     An entity whose sprite is displayed in the ui in place of the actual recipe result.
    /// </summary>
    [DataField]
    public SpriteSpecifier? Icon;

    [ViewVariables(VVAccess.ReadWrite), DataField("map")]
    public HashSet<string>? MapKeys;

    [DataField]
    public Color DefaultColor = Color.White;

    [DataField]
    public bool Recolorable = true;
}
