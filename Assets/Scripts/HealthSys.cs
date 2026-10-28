using UnityEngine;
using UnityEngine.Events;

public class HealthSys : MonoBehaviour
{
    [SerializeField] private int currentHealth = 100;
    public UnityEvent OnDeath;

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        } 
    }

    private void Die()
    {
        OnDeath?.Invoke();
        gameObject.SetActive(false);
    }
}
