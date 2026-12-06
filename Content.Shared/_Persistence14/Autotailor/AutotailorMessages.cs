using Content.Shared._Persistence14.Autotailor.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Persistence14.Autotailor;

[Serializable, NetSerializable]
public sealed class AutotailorUpdateState : BoundUserInterfaceState
{
    public List<ProtoId<AutotailorClothingTypePrototype>> ClothingTypes;

    public ProtoId<AutotailorClothingTypePrototype>? CurrentlyProducing;

    public AutotailorUpdateState(List<ProtoId<AutotailorClothingTypePrototype>> clothingTypes, ProtoId<AutotailorClothingTypePrototype>? currentlyProducing = null)
    {
        ClothingTypes = clothingTypes;
        CurrentlyProducing = currentlyProducing;
    }
}

/// <summary>
///     Sent to the server to sync material storage and the recipe queue.
/// </summary>
[Serializable, NetSerializable]
public sealed class AutotailorSyncRequestMessage : BoundUserInterfaceMessage
{

}

/// <summary>
///     Sent to the server when a client queues a new recipe.
/// </summary>
[Serializable, NetSerializable]
public sealed class AutotailorQueueRecipeMessage : BoundUserInterfaceMessage
{
    public readonly string ID;
    public readonly int Quantity;
    public AutotailorQueueRecipeMessage(string id, int quantity)
    {
        ID = id;
        Quantity = quantity;
    }
}

[NetSerializable, Serializable]
public enum AutotailorUiKey
{
    Key,
}
