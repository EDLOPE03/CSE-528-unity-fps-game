using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 50;

    private int currentHealth;
    private EnemyManager manager;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void SetManager(EnemyManager enemyManager)
    {
        manager = enemyManager;
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (manager != null)
        {
            manager.EnemyDefeated();
        }

        Destroy(gameObject);
    }
}