
using UnityEngine;
using System;

public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0;

    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (IsDead || damage <= 0)
            return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - damage);

        if (!IsDead)
        {
            AudioManager.Instance?.PlayDamage();
        }

        Debug.Log(
            $"{gameObject.name} recebeu {damage} de dano. " +
            $"Vida: {CurrentHealth}/{maxHealth}"
        );

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

        if (IsDead)
            OnDeath?.Invoke();
    }

    public void Heal(int amount)
    {
        if (IsDead || amount <= 0)
            return;

        CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);

        OnHealthChanged?.Invoke(CurrentHealth, maxHealth);
    }
}
