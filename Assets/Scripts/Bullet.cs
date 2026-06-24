using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 8f;
    public float lifeTime = 2f;

    private float direction = 1f;
    private SpriteRenderer spriteRenderer;

    private void Awake()
{
    spriteRenderer = GetComponent<SpriteRenderer>();
}

    private void OnEnable()
    {
        Invoke(nameof(DeactivateBullet), lifeTime);
    }

    private void Update()
    {
        
        transform.position += Vector3.right * direction * speed * Time.deltaTime;
    }

    public void SetDirection(float newDirection)
    {
        direction = newDirection;

        if (direction < 0)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    private void DeactivateBullet()
    {
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        CancelInvoke();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            return;
        }
        IDamageable damageable = collision.GetComponent<IDamageable>();

        if (damageable != null)
        {
            damageable.TakeDamage(1);
            gameObject.SetActive(false);
        }
    }
}