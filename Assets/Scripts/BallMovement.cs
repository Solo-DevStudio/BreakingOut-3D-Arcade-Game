using UnityEngine;

public class BallMovement : MonoBehaviour
{
    public float ballSpeed = 15f;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        // Launch the ball upwards and slightly right to start
        rb.velocity = new Vector3(1f, 1f, 0f).normalized * ballSpeed;
    }

    void FixedUpdate()
    {
        Vector3 currentVelocity = rb.velocity;

        // 1. Prevent infinite horizontal bouncing (stuck moving purely left/right)
        if (Mathf.Abs(currentVelocity.y) < 0.5f)
        {
            // Give it a tiny vertical nudge
            currentVelocity.y = currentVelocity.y < 0 ? -1f : 1f;
        }

        // 2. Prevent infinite vertical bouncing (stuck moving purely up/down)
        if (Mathf.Abs(currentVelocity.x) < 0.5f)
        {
            // Give it a tiny horizontal nudge
            currentVelocity.x = currentVelocity.x < 0 ? -1f : 1f;
        }

        // Force the ball to ALWAYS move at the exact speed you set
        rb.velocity = currentVelocity.normalized * ballSpeed;
    }

    // This runs every time the ball crashes into something
    void OnCollisionEnter(Collision collision)
    {
        // Check if the thing we hit is the Paddle
        if (collision.gameObject.name == "Paddle")
        {
            float hitPoint = transform.position.x - collision.transform.position.x;
            float randomJitter = Random.Range(-0.2f, 0.2f);

            // Create a new direction bouncing UP (1f on the Y axis)
            Vector3 newDirection = new Vector3(hitPoint + randomJitter, 1f, 0f).normalized;
            rb.velocity = newDirection * ballSpeed;
        }
    }
}