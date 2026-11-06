using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Array;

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

    [ViewVariables(VVAccess.ReadWrite), DataField]
    public string Sprite;

    [DataField]
    public Color Color = Color.White;
}
