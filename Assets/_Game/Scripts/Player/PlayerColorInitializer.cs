using UnityEngine;

[RequireComponent(typeof(WarriorAppearance))]
public class PlayerColorInitializer : MonoBehaviour
{
    private void Start()
    {
        WarriorAppearance appearance =
            GetComponent<WarriorAppearance>();

        if (GameSettings.HasSelectedColor)
        {
            appearance.SetColor(
                GameSettings.SelectedColor
            );
        }
    }
}