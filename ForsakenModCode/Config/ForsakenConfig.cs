using BaseLib.Config;

namespace ForsakenMod.ForsakenModCode.Config;

public enum GhoulLayout
{
    Default,
    Semicircle
}

public sealed class ForsakenConfig : SimpleModConfig
{
    private static GhoulLayout _ghoulSlotLayout = GhoulLayout.Default;

    internal static event Action? GhoulSlotLayoutChanged;

    public static GhoulLayout GhoulSlotLayout
    {
        get => _ghoulSlotLayout;
        set
        {
            if (_ghoulSlotLayout == value)
                return;

            _ghoulSlotLayout = value;
            GhoulSlotLayoutChanged?.Invoke();
        }
    }
}
