using Content.Shared.Materials;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization.TypeSerializers.Implementations.Custom.Prototype.Array;
using Robust.Shared.Utility;

namespace Content.Shared._Persistence14.Autotailor.Prototypes;

/// <summary>
/// This is a prototype for...
/// </summary>
[Prototype]
public sealed partial class AutotailorClothingTypePrototype : IPrototype, IInheritingPrototype
{
    [ViewVariables]
    [IdDataField]
    public string ID { get; private set; } = default!;

    /// <inheritdoc/>
    [ParentDataField(typeof(AbstractPrototypeIdArraySerializer<AutotailorClothingTypePrototype>))]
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
    ///     The prototype name of the resulting entity when the recipe is printed.
    /// </summary>
    [DataField]
    public EntProtoId? Result;

    /// <summary>
    ///     An entity whose sprite is displayed in the ui in place of the actual recipe result.
    /// </summary>
    [DataField]
    public SpriteSpecifier? Icon;

    [DataField("completetime")]
    public TimeSpan CompleteTime = TimeSpan.FromSeconds(5);

    /// <summary>
    ///     The materials required to produce this recipe.
    ///     Takes a material ID as string.
    /// </summary>
    [DataField]
    public Dictionary<ProtoId<MaterialPrototype>, int> Materials = new();

    [DataField]
    public List<AutotailorClothingLayerPrototype> Layers;
}
