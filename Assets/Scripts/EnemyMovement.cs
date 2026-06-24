using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int damageAmount = 1;
    public float damageCooldown = 1f;

    private Transform player;
    private float nextDamageTime = 0f;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

   private void Update()
{
    if (player == null) return;

    Vector3 targetPosition = new Vector3(
        player.position.x,
        transform.position.y,
        transform.position.z
    );

    transform.position = Vector2.MoveTowards(
        transform.position,
        targetPosition,
        moveSpeed * Time.deltaTime
    );
}

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && Time.time >= nextDamageTime)
        {
            IDamageable damageable = collision.GetComponent<IDamageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damageAmount);
                nextDamageTime = Time.time + damageCooldown;
            }
        }
    }
}