using Content.Shared.Materials;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;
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

    [DataField("sprite")]
    public string RsiPath;

    [DataField("completetime")] // Copied from lathe recipes, I don't know why this is all lowercase. 4 instead of 5 to match the speed of making jumpsuits.
    public TimeSpan CompleteTime = TimeSpan.FromSeconds(4);

    /// <summary>
    ///     The materials required to produce this recipe.
    ///     Takes a material ID as string.
    /// </summary>
    [DataField]
    public Dictionary<ProtoId<MaterialPrototype>, int> Materials = new();

    [DataField]
    public bool ApplyMaterialDiscount = true;

    [DataField]
    public Dictionary<string, AutotailorClothingLayer> Layers;
}

[DataDefinition]
[Serializable, NetSerializable]
public partial struct AutotailorClothingLayer
{
    /// <summary>
    ///     Name displayed in the autotailor GUI.
    /// </summary>
    [DataField]
    public LocId? Name;

    [DataField]
    public Dictionary<string, AutotailorClothingSprite> Sprites;
}

[DataDefinition]
[Serializable, NetSerializable]
public partial struct AutotailorClothingSprite
{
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
