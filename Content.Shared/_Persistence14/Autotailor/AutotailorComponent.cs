using Robust.Shared.Serialization;

namespace Content.Shared._Persistence14.Autotailor;


/// <summary>
/// This is used for...
/// </summary>
[RegisterComponent]
public sealed partial class AutotailorComponent : Component
{

}

[NetSerializable, Serializable]
public enum AutotailorUiKey
{
    Key,
}

[Serializable, NetSerializable]
public sealed class AutotailorBoundInterfaceState : BoundUserInterfaceState
{
    public AutotailorBoundInterfaceState()
    {
    }
}
