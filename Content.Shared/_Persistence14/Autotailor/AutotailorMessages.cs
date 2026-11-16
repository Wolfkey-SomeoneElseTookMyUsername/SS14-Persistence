using Content.Shared._Persistence14.Autotailor.Prototypes;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Persistence14.Autotailor;

[Serializable, NetSerializable]
public sealed class AutotailorUpdateState : BoundUserInterfaceState
{
    public List<ProtoId<AutotailorClothingTypePrototype>> ClothingTypes;

    public AutotailorPrintBatch[] Queue;

    public ProtoId<AutotailorClothingTypePrototype>? CurrentlyProducing;

    public AutotailorUpdateState(List<ProtoId<AutotailorClothingTypePrototype>> clothingTypes, AutotailorPrintBatch[] queue, ProtoId<AutotailorClothingTypePrototype>? currentlyProducing = null)
    {
        ClothingTypes = clothingTypes;
        Queue = queue;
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

/// <summary>
///     Sent to the server to remove a batch from the queue.
/// </summary>
[Serializable, NetSerializable]
public sealed class AutotailorDeleteRequestMessage(int index) : BoundUserInterfaceMessage
{
    public int Index = index;
}

/// <summary>
///     Sent to the server to move the position of a batch in the queue.
/// </summary>
[Serializable, NetSerializable]
public sealed class AutotailorMoveRequestMessage(int index, int change) : BoundUserInterfaceMessage
{
    public int Index = index;
    public int Change = change;
}

/// <summary>
///     Sent to the server to stop producing the current item.
/// </summary>
[Serializable, NetSerializable]
public sealed class AutotailorAbortFabricationMessage() : BoundUserInterfaceMessage
{
}

[NetSerializable, Serializable]
public enum AutotailorUiKey
{
    Key,
}
