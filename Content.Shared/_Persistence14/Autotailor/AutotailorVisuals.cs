using Robust.Shared.Serialization;

namespace Content.Shared._Persistence14.Autotailor
{
    /// <summary>
    /// Stores bools for if the machine is on
    /// and if it's currently running and/or inserting.
    /// Used for the visualizer
    /// </summary>
    [Serializable, NetSerializable]
    public enum AutotailorVisuals : byte
    {
        IsRunning,
    }
}
