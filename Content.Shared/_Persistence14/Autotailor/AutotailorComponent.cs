using Content.Shared._Persistence14.Autotailor.Prototypes;
using Robust.Shared.Audio;
using Robust.Shared.GameStates;
using Robust.Shared.Prototypes;
using Robust.Shared.Serialization;

namespace Content.Shared._Persistence14.Autotailor;


/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent, NetworkedComponent, AutoGenerateComponentState]
public sealed partial class AutotailorComponent : Component
{
    /// <summary>
    /// All of the types of clothing the autotailor can print.
    /// </summary>
    [DataField]
    public List<ProtoId<AutotailorClothingTypePrototype>> ClothingTypes = new();

    /// <summary>
    /// The autotailor's construction queue.
    /// </summary>
    /// <remarks>
    /// This is a LinkedList to allow for constant time insertion/deletion (vs a List), and more efficient
    /// moves (vs a Queue).
    /// </remarks>
    [DataField]
    public LinkedList<AutotailorPrintBatch> Queue = new();

    /// <summary>
    /// The sound that plays when the autotailor is producing an item, if any
    /// </summary>
    [DataField]
    public SoundSpecifier? ProducingSound;

    /// <summary>
    /// The default amount that's displayed in the UI for selecting the print amount.
    /// </summary>
    [DataField, AutoNetworkedField]
    public int DefaultProductionAmount = 1;

    #region Visualizer info
    [DataField]
    public string? IdleState;

    [DataField]
    public string? RunningState;

    [DataField]
    public string? UnlitIdleState;

    [DataField]
    public string? UnlitRunningState;
    #endregion

    /// <summary>
    /// The clothing the autotailor is currently producing
    /// </summary>
    [ViewVariables]
    public AutotailorPrint CurrentPrint;

    #region MachineUpgrading
    /// <summary>
    /// A modifier that changes how long it takes to print a recipe
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite)]
    public float TimeMultiplier = 1;

    /// <summary>
    /// A modifier that changes how much of a material is needed to print a recipe
    /// </summary>
    [DataField, ViewVariables(VVAccess.ReadWrite), AutoNetworkedField]
    public float MaterialUseMultiplier = 1;
    #endregion
}

public sealed class AutotailorGetTypesEvent : EntityEventArgs
{
    public readonly EntityUid Tailor;
    public readonly AutotailorComponent Comp;

    public bool GetUnavailable;

    public Dictionary<ProtoId<AutotailorClothingTypePrototype>, int> Types = new();

    public AutotailorGetTypesEvent(Entity<AutotailorComponent> tailor, bool forced)
    {
        (Tailor, Comp) = tailor;
        GetUnavailable = forced;
    }
}

[DataDefinition]
[Serializable]
public sealed partial class AutotailorPrintBatch
{
    public AutotailorPrint Print;
    public int ItemsPrinted;
    public int ItemsRequested;

    public AutotailorPrintBatch(AutotailorPrint print, int itemsPrinted, int itemsRequested)
    {
        Print = print;
        ItemsPrinted = itemsPrinted;
        ItemsRequested = itemsRequested;
    }
}

[DataDefinition]
[Serializable]
public partial struct AutotailorPrint
{
    public ProtoId<AutotailorClothingTypePrototype> Type;
    public Dictionary<ProtoId<AutotailorClothingLayerPrototype>, ProtoId<AutotailorLayerSpritePrototype>> Layers = new();
}

[Serializable, NetSerializable]
public sealed class AutotailorBoundInterfaceState : BoundUserInterfaceState
{
    public AutotailorBoundInterfaceState()
    {
    }
}
