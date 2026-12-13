using UnityEngine;

public static class GameSettings
{
    public static WarriorColor SelectedColor { get; private set; }
        = WarriorColor.Blue;

    public static bool HasSelectedColor { get; private set; }

    public static void SelectColor(WarriorColor color)
    {
        SelectedColor = color;
        HasSelectedColor = true;
    }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSettings()
    {
        SelectedColor = WarriorColor.Blue;
        HasSelectedColor = false;
    }
}