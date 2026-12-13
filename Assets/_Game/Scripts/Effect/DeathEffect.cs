using UnityEngine;
using System.Collections;

public class DeathEffect : MonoBehaviour
{
    [Header("Effect Settings")]
    [SerializeField, Min(0.1f)]
    private float duration = 1.8f;

    private IEnumerator Start()
    {
        yield return new WaitForSecondsRealtime(duration);

        Destroy(gameObject);
    }
}