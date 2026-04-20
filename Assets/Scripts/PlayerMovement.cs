using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 10f;
    public float maxX = 7.5f;
    float movementHorizontal;

    [Header("Trails")]
    public TrailRenderer leftTrail;
    public TrailRenderer rightTrail;

    void Update()
    {
        movementHorizontal = Input.GetAxis("Horizontal");

        // Keep the paddle within the bounds (Your original working movement code!)
        if ((movementHorizontal > 0 && transform.position.x < maxX) || (movementHorizontal < 0 && transform.position.x > -maxX))
        {
            transform.Translate(Vector3.right * movementHorizontal * speed * Time.deltaTime);
        }

        // --- NEW TRAIL LOGIC ---
        // If moving RIGHT (leave a trail on the left side)
        if (movementHorizontal > 0.05f)
        {
            if (leftTrail != null) leftTrail.emitting = true;
            if (rightTrail != null) rightTrail.emitting = false;
        }
        // If moving LEFT (leave a trail on the right side)
        else if (movementHorizontal < -0.05f)
        {
            if (leftTrail != null) leftTrail.emitting = false;
            if (rightTrail != null) rightTrail.emitting = true;
        }
        // If STANDING STILL (turn both off)
        else
        {
            if (leftTrail != null) leftTrail.emitting = false;
            if (rightTrail != null) rightTrail.emitting = false;
        }
    }

    // This requires your Paddle to have a 3D Collider (like a Box Collider) and a Rigidbody
    private void OnCollisionEnter(Collision collision)
    {
        // If the object hitting the paddle is the ball...
        if (collision.gameObject.name == "Ball")
        {
            // Grab the Audio Source on the paddle and tell it to play!
            GetComponent<AudioSource>().Play();
        }
    }
}