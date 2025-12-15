using UnityEngine;

public class BullyAI : MonoBehaviour
{
    [Header("Settings")]
    public float chaseSpeed = 3f;
    public float detectionRange = 5f; // How close you must be for him to see you
    public bool hasSeenPlayer = false; // Remembers if he started chasing
    
    [Header("Target")]
    public Transform target; 
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (target != null)
        {
            float dist = Vector2.Distance(transform.position, target.position);

            // If player is close enough, start the chase!
            if (dist < detectionRange)
            {
                hasSeenPlayer = true;
            }

            // If we have seen the player, CHASE!
            if (hasSeenPlayer)
            {
                ChaseTarget();
            }
        }
    }

    void ChaseTarget()
    {
        Vector2 direction = (target.position - transform.position).normalized;
        Vector2 newPos = rb.position + direction * chaseSpeed * Time.fixedDeltaTime;
        rb.MovePosition(newPos);
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Game Over! Bully caught the player.");
            Time.timeScale = 0; 

            // You can add: Time.timeScale = 0; // To pause the game
        }
    }
    
    // This draws a red circle in the Scene view so you can see the vision range
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}