using UnityEngine;

public class Brick : MonoBehaviour
{
    private GameOver gameOverManager;
    private bool isDestroyed = false;

    [Header("Brick Settings")]
    public int health = 1; // Default is 1. Change to 2 in Inspector for tough bricks!
    public Material crackedMaterial; // Drag your cracked texture material here
    private MeshRenderer meshRenderer; // Used to swap the paint job

    [Header("Effects")]
    public GameObject explosionPrefab;

    [Header("Audio")]
    public AudioClip breakSound;

    void Start()
    {
        gameOverManager = GameObject.Find("GameOver").GetComponent<GameOver>();
        meshRenderer = GetComponent<MeshRenderer>(); // Grab the mesh renderer so we can paint it later

        if (gameOverManager != null)
        {
            gameOverManager.RegisterBrick();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        // If this brick is already marked as destroyed, immediately stop!
        if (isDestroyed) return;

        if (collision.gameObject.name == "Ball")
        {
            // Take 1 damage
            health--;

            // --- FIRST HIT (SURVIVES) ---
            if (health > 0)
            {
                // Swap the material to the cracked version
                if (crackedMaterial != null && meshRenderer != null)
                {
                    meshRenderer.material = crackedMaterial;
                }

                // Play the sound effect for the impact, but don't blow up yet!
                if (breakSound != null)
                {
                    AudioSource.PlayClipAtPoint(breakSound, transform.position);
                }

                return; // STOP READING CODE HERE. This prevents the explosion logic below from running!
            }

            // --- SECOND HIT (DESTROYED) ---

            // Lock the latch! It is impossible for this code to run twice now.
            isDestroyed = true;

            // --- SCORING ---
            int pointsToGive = Random.Range(0, 2) == 0 ? 2 : 5;
            if (gameOverManager != null) gameOverManager.AddScore(pointsToGive);

            // --- AUDIO ---
            if (breakSound != null)
            {
                AudioSource.PlayClipAtPoint(breakSound, transform.position);
            }

            // --- PARTICLES ---
            if (explosionPrefab != null)
            {
                GameObject explosion = Instantiate(explosionPrefab, transform.position, transform.rotation);
                Destroy(explosion, 1f);
            }

            // --- WIN LOGIC ---
            if (gameOverManager != null)
            {
                gameOverManager.RemoveBrick();
            }

            // --- CAMERA SHAKE ---
            CameraShake cameraShake = Camera.main.GetComponent<CameraShake>();
            if (cameraShake != null)
            {
                cameraShake.StartCoroutine(cameraShake.Shake(0.1f, 0.1f));
            }

            // --- DESTROY BRICK ---
            Destroy(gameObject);
        }
    }
}