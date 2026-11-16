using System.Diagnostics.CodeAnalysis;
using Content.Shared._Persistence14.Autotailor.Prototypes;
using Content.Shared.Materials;
using JetBrains.Annotations;
using Robust.Shared.Prototypes;
using Robust.Shared.Utility;

namespace Content.Shared._Persistence14.Autotailor;

/// <summary>
/// This handles...
/// </summary>
public abstract partial class SharedAutotailorSystem : EntitySystem
{
    [Dependency] private SharedMaterialStorageSystem _materialStorage = default!;

    public readonly Dictionary<string, List<AutotailorClothingTypePrototype>> InverseClothingTypes = new();
    public const int MaxItemsPerRequest = 10_000;
    public override void Initialize()
    {
        base.Initialize();

        //SubscribeLocalEvent<AutotailorComponent, ExaminedEvent>(OnExamined);
        //SubscribeLocalEvent<PrototypesReloadedEventArgs>(OnPrototypesReloaded);

        //BuildInverseClothingTypeDictionary();
    }

    /// <summary>
    /// Get the set of all clothing types that an autotailor could possibly ever create.
    /// </summary>
    public HashSet<ProtoId<AutotailorClothingTypePrototype>> GetAllPossibleClothingTypes(AutotailorComponent component)
    {
        var clothingTypes = new HashSet<ProtoId<AutotailorClothingTypePrototype>>();
        foreach (var pack in component.ClothingTypes)
        {
            clothingTypes.Add(ProtoMan.Index(pack));
        }

        return clothingTypes;
    }

    [PublicAPI]
    public bool CanProduce(EntityUid uid, string clothingType, int amount = 1, AutotailorComponent? component = null)
    {
        return ProtoMan.TryIndex<AutotailorClothingTypePrototype>(clothingType, out var proto) && CanProduce(uid, proto, amount, component);
    }

    public bool CanProduce(EntityUid uid, AutotailorClothingTypePrototype clothingType, int amount = 1, AutotailorComponent? component = null)
    {
        if (!Resolve(uid, ref component))
            return false;
        if (!HasClothingType(uid, clothingType, component))
            return false;
        if (amount <= 0)
            return false;

        foreach (var (material, needed) in clothingType.Materials)
        {
            var adjustedAmount = AdjustMaterial(needed, clothingType.ApplyMaterialDiscount, component.MaterialUseMultiplier);

            if (_materialStorage.GetMaterialAmount(uid, material) < adjustedAmount * amount)
                return false;
        }
        return true;
    }

    public static int AdjustMaterial(int original, bool reduce, float multiplier)
        => reduce ? (int)MathF.Ceiling(original * multiplier) : original;

    protected abstract bool HasClothingType(EntityUid uid, AutotailorClothingTypePrototype clothingType, AutotailorComponent component);

    private void OnPrototypesReloaded(PrototypesReloadedEventArgs obj)
    {
        if (!obj.WasModified<AutotailorClothingTypePrototype>())
            return;
        BuildInverseClothingTypeDictionary();
    }

    private void BuildInverseClothingTypeDictionary()
    {
        InverseClothingTypes.Clear();
        foreach (var latheClothingType in ProtoMan.EnumeratePrototypes<AutotailorClothingTypePrototype>())
        {
            if (latheClothingType.Result is not { } result)
                continue;

            InverseClothingTypes.GetOrNew(result).Add(latheClothingType);
        }
    }

    public bool TryGetClothingTypesFromEntity(string prototype, [NotNullWhen(true)] out List<AutotailorClothingTypePrototype>? clothingTypes)
    {
        clothingTypes = new();
        if (InverseClothingTypes.TryGetValue(prototype, out var r))
            clothingTypes.AddRange(r);
        return clothingTypes.Count != 0;
    }

    public string GetClothingTypeName(ProtoId<AutotailorClothingTypePrototype> proto)
    {
        return GetClothingTypeName(ProtoMan.Index(proto));
    }

    public string GetClothingTypeName(AutotailorClothingTypePrototype proto)
    {
        if (!string.IsNullOrWhiteSpace(proto.Name))
            return Loc.GetString(proto.Name);

        if (proto.Result is { } result)
        {
            return ProtoMan.Index(result).Name;
        }

        return string.Empty;
    }

    [PublicAPI]
    public string GetClothingTypeDescription(ProtoId<AutotailorClothingTypePrototype> proto)
    {
        return GetClothingTypeDescription(ProtoMan.Index(proto));
    }

    public string GetClothingTypeDescription(AutotailorClothingTypePrototype proto)
    {
        if (!string.IsNullOrWhiteSpace(proto.Description))
            return Loc.GetString(proto.Description);

        if (proto.Result is { } result)
        {
            return ProtoMan.Index(result).Description;
        }

        return string.Empty;
    }
}
