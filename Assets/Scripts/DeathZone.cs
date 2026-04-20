using UnityEngine;

public class DeathZone : MonoBehaviour
{
    public GameOver gameOverScript;

    // Changed from OnTriggerEnter2D to OnTriggerEnter (3D)
    // Changed parameter from Collider2D to Collider (3D)
    private void OnTriggerEnter(Collider other)
    {
        // We use "other" instead of "collision" for 3D triggers
        if (other.CompareTag("Player"))
        {
            gameOverScript.LoseLife();
        }
    }
}