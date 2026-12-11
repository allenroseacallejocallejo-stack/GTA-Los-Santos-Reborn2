
using UnityEngine;

public class HealthSystem : MonoBehaviour
{
    public float maxHealth = 100f;
    public float currentHealth = 100f;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float amount)
    {
        currentHealth -= Mathf.Abs(amount);
        currentHealth = Mathf.Clamp(
            currentHealth, 0f, maxHealth
        );

        Debug.Log("Health: " + currentHealth);

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void Heal(float amount)
    {
        currentHealth += Mathf.Abs(amount);
        currentHealth = Mathf.Clamp(
            currentHealth, 0f, maxHealth
        );

        Debug.Log("Health restored: " + currentHealth);
    }

    private void Die()
    {
        Debug.Log("Allen has been defeated!");
    }
}
