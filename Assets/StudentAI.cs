using UnityEngine;

public class StudentAI : MonoBehaviour
{
    [Header("Settings")]
    public float moveSpeed = 6f;
    public float stopDistance = 1.5f;
    public bool isRescued = false;

    [Header("References")]
    public Transform player; 
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer; // Reference to change color

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>(); // Get the sprite
    }

    void FixedUpdate()
    {
        if (isRescued && player != null)
        {
            float dist = Vector2.Distance(transform.position, player.position);

            if (dist > stopDistance)
            {
                Vector2 direction = (player.position - transform.position).normalized;
                Vector2 newPos = rb.position + direction * moveSpeed * Time.fixedDeltaTime;
                rb.MovePosition(newPos);
            }
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Student Rescued!");
            isRescued = true;

            // CHANGE COLOR TO GREEN
            if (spriteRenderer != null) 
            {
                spriteRenderer.color = Color.green;
            }
            
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>());
        }
    }
}