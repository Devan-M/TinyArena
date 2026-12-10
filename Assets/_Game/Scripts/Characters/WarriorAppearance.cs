
using UnityEngine;

public enum WarriorColor
{
    Blue,
    Purple,
    Red,
    Yellow
}

[RequireComponent(typeof(Animator))]
public class WarriorAppearance : MonoBehaviour
{
    [Header("Animator Controllers")]
    [SerializeField] private AnimatorOverrideController blue;
    [SerializeField] private AnimatorOverrideController purple;
    [SerializeField] private AnimatorOverrideController red;
    [SerializeField] private AnimatorOverrideController yellow;

    [Header("Initial Color")]
    [SerializeField] private WarriorColor initialColor;

    public WarriorColor CurrentColor { get; private set; }

    private Animator anim;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        SetColor(initialColor);
    }

    public void SetColor(WarriorColor color)
    {
        CurrentColor = color;

        switch (color)
        {
            case WarriorColor.Blue:
                anim.runtimeAnimatorController = blue;
                break;

            case WarriorColor.Purple:
                anim.runtimeAnimatorController = purple;
                break;

            case WarriorColor.Red:
                anim.runtimeAnimatorController = red;
                break;

            case WarriorColor.Yellow:
                anim.runtimeAnimatorController = yellow;
                break;
        }
    }
}
