using UnityEngine;

public class ZombieHealth : MonoBehaviour
{
    public int maxHealth = 50;
    public bool requiresFire = false;   // tick this on the boss
    private int currentHealth;
    private bool isDead;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (isDead) return;
        if (requiresFire && !OrbPickup.hasFire) return;

        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        isDead = true;

        if (GameStats.Instance != null)
        {
            if (requiresFire) GameStats.Instance.BossKilled(); // boss
            else GameStats.Instance.AddKill();                 // normal zombie
        }

        Destroy(gameObject);
    }
}