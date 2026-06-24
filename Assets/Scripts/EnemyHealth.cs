using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    public int health = 1;

    public void TakeDamage(int damageAmount)
    {
        health -= damageAmount;

        if (health <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        GameManager.Instance.EnemyDied();
        Destroy(gameObject);
    }
}