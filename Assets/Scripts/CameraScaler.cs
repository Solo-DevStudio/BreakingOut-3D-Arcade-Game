using UnityEngine;

// This tag makes the script run even when you aren't pressing Play!
[ExecuteAlways]
public class CameraScaler : MonoBehaviour
{
    public Vector2 targetResolution = new Vector2(9, 16);

    [Header("Your Normal Camera Settings")]
    public float baseFOV = 60f; // Set this to whatever looks good on a normal screen

    private Camera cam;

    void Update()
    {
        // Grab the camera if we haven't already
        if (cam == null) cam = GetComponent<Camera>();
        if (cam == null) return;

        // Calculate aspect ratios
        float targetAspect = targetResolution.x / targetResolution.y;
        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        // If the screen is narrower than our target, zoom out (increase FOV)
        if (scaleHeight < 1.0f && !cam.orthographic)
        {
            float radAngle = baseFOV * Mathf.Deg2Rad;
            float radHFOV = 2 * Mathf.Atan(Mathf.Tan(radAngle * 0.5f) * targetAspect);
            cam.fieldOfView = 2 * Mathf.Atan(Mathf.Tan(radHFOV * 0.5f) / windowAspect) * Mathf.Rad2Deg;
        }
        else if (!cam.orthographic)
        {
            // If the screen is wide enough, use the default FOV
            cam.fieldOfView = baseFOV;
        }
    }
}