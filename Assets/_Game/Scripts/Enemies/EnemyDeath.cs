using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyDeath : MonoBehaviour
{
    [Header("Death Effect")]
    [SerializeField] private GameObject deathEffectPrefab;

    private Health health;
    private bool deathHandled;

    private void Awake()
    {
        health = GetComponent<Health>();
    }

    private void OnEnable()
    {
        health.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        health.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (deathHandled)
            return;

        deathHandled = true;

        AudioManager.Instance?.PlayEnemyDeath();

        if (deathEffectPrefab != null)
        {
            Instantiate(
                deathEffectPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemyKill();
        }

        Destroy(gameObject);
    }
}