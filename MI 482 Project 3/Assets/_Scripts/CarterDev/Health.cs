using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Simple health component with a damage cooldown (invulnerability window).
/// Attach to the player (or anything that can take damage).
/// </summary>
public class Health : MonoBehaviour
{
    [Header("Health")]
    [Tooltip("Maximum health value.")]
    public float maxHealth = 100f;

    [Tooltip("Seconds after taking damage before this object can be damaged again.")]
    public float damageCooldown = 1f;

    [Header("Events")]
    public UnityEvent<float> onDamaged;   // passes the damage amount
    public UnityEvent onDeath;

    public float CurrentHealth { get; private set; }
    public bool IsDead => CurrentHealth <= 0f;
    public bool CanTakeDamage => !IsDead && Time.time >= nextDamageTime;

    private float nextDamageTime;

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    /// <summary>
    /// Applies damage if the cooldown has elapsed.
    /// Returns true if damage was actually applied.
    /// </summary>
    public bool TakeDamage(float amount)
    {
        if (amount <= 0f || !CanTakeDamage) return false;

        CurrentHealth = Mathf.Max(CurrentHealth - amount, 0f);
        nextDamageTime = Time.time + damageCooldown;

        onDamaged?.Invoke(amount);
        Debug.Log($"{name} took {amount} damage. Health: {CurrentHealth}/{maxHealth}");

        if (IsDead)
        {
            onDeath?.Invoke();
            Debug.Log($"{name} died.");
        }

        return true;
    }

    public void Heal(float amount)
    {
        if (IsDead || amount <= 0f) return;
        CurrentHealth = Mathf.Min(CurrentHealth + amount, maxHealth);
    }

    public void ResetHealth()
    {
        CurrentHealth = maxHealth;
        nextDamageTime = 0f;
    }
}