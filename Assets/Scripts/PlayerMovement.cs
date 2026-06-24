using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [Header ("Movement Settings")]
    public float runSpeed = 5f;
    public float walkSpeed = 3F;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded;
    

    private Rigidbody2D rb;
    private float currentSpeed;
    private float horizontalInput;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private float firePointX;

    [Header("Shooting Settings")]
    public Transform firePoint;
    public BulletPool bulletPool;
    public float fireCooldown = 0.3f;

    private float nextFireTime = 0f;

        void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        firePointX = Mathf.Abs(firePoint.localPosition.x);
    }

    
    void Update()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = runSpeed;
        }
        else
        {
            currentSpeed = walkSpeed;
        }

        if(Input.GetButtonDown("Jump") && isGrounded)
        {     
            Jump();
            animator.SetTrigger("Jumping");
        }

        if (horizontalInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (horizontalInput < 0)
        {
            spriteRenderer.flipX = true;
        }

        if (Input.GetMouseButtonDown(0) && Time.time >= nextFireTime)
        {
            Shoot();
            animator.SetTrigger("Shooting");
            nextFireTime = Time.time + fireCooldown;
        }
    }

    void FixedUpdate()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position,groundCheckRadius,groundLayer);
        rb.velocity = new Vector2(horizontalInput * currentSpeed, rb.velocity.y);

         animator.SetFloat("Speed", Mathf.Abs(horizontalInput));
         animator.SetBool("isGrounded", isGrounded);
         animator.SetBool("isRunning", Input.GetKey(KeyCode.LeftShift) && horizontalInput != 0);
    }

    void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);

    }
    void Shoot()
    {
        Vector3 firePointPosition = firePoint.localPosition;

        if (spriteRenderer.flipX)
        {
            firePointPosition.x = -firePointX;
        }
        else
        {
            firePointPosition.x = firePointX;
        }

        firePoint.localPosition = firePointPosition;
        GameObject bullet = bulletPool.GetBullet();

        if (bullet != null)
        {
            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = firePoint.rotation;

            Bullet bulletScript = bullet.GetComponent<Bullet>();
            if (spriteRenderer.flipX)
            {
                bulletScript.SetDirection(-1f);
            }
            else
            {
                bulletScript.SetDirection(1f);
            }
            
            bullet.SetActive(true);
        }
    }
}
