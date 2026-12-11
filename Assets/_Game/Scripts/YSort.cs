using UnityEngine;

public class YSort : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Collider2D sortingCollider;

    [Header("Sorting Settings")]
    [SerializeField] private int sortingMultiplier = 100;
    [SerializeField] private int sortingOffset = 0;

    void Awake()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (sortingCollider == null)
        {
            sortingCollider = GetComponent<Collider2D>();
        }
    }

    void LateUpdate()
    {
        if (spriteRenderer == null)
            return;

        float yPosition = sortingCollider != null
            ? sortingCollider.bounds.min.y
            : transform.position.y;

        spriteRenderer.sortingOrder = Mathf.Clamp(
            Mathf.RoundToInt(-yPosition * sortingMultiplier)
            + sortingOffset,
            -32768,
            32767
        );
    }
}