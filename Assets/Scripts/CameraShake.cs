using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    // This is a special function that runs over time
    public IEnumerator Shake(float duration, float magnitude)
    {
        // Remember exactly where the camera started
        Vector3 originalPos = transform.localPosition;

        float elapsed = 0.0f;

        // Keep shaking until the time runs out
        while (elapsed < duration)
        {
            // Pick a random tiny number for X and Y
            float x = Random.Range(-1f, 1f) * magnitude;
            float y = Random.Range(-1f, 1f) * magnitude;

            // Move the camera to that random jittery spot
            transform.localPosition = new Vector3(x, y, originalPos.z);

            elapsed += Time.deltaTime;

            yield return null; // Wait for the next frame before looping
        }

        // Snap the camera perfectly back to the center when done!
        transform.localPosition = originalPos;
    }
}