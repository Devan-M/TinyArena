
using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyDeath : MonoBehaviour
{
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

        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterEnemyKill();
        }

        Destroy(gameObject);
    }
}
