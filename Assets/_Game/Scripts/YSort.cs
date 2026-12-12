
using UnityEngine;
using UnityEngine.Serialization;

public class YSort : MonoBehaviour
{
    [Header("References")]
    [FormerlySerializedAs("spriteRenderer")]
    [SerializeField] private Renderer targetRenderer;
    [SerializeField] private Collider2D sortingCollider;

    [Header("Sorting Settings")]
    [SerializeField] private int sortingMultiplier = 100;
    [SerializeField] private int sortingOffset = 0;

    void Awake()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponentInChildren<Renderer>();
        }

        if (sortingCollider == null)
        {
            sortingCollider = GetComponent<Collider2D>();
        }
    }

    void LateUpdate()
    {
        if (targetRenderer == null)
            return;

        float yPosition = sortingCollider != null
            ? sortingCollider.bounds.min.y
            : transform.position.y;

        targetRenderer.sortingOrder = Mathf.Clamp(
            Mathf.RoundToInt(-yPosition * sortingMultiplier)
            + sortingOffset,
            -32768,
            32767
        );
    }
}
