using UnityEngine;

public class CameraAspectFitter3D : MonoBehaviour
{
    [Header("Your Target Resolution")]
    [Tooltip("The width you designed the game for (Usually 1920)")]
    public float targetWidth = 1920f;
    [Tooltip("The height you designed the game for (Usually 1080)")]
    public float targetHeight = 1080f;

    private Camera cam;
    private float targetAspect;
    private float initialFOV;

    void Start()
    {
        cam = GetComponent<Camera>();

        // Remember the Field of View you set in the editor
        initialFOV = cam.fieldOfView;

        // Calculate the ideal aspect ratio (1920 / 1080 = 1.777)
        targetAspect = targetWidth / targetHeight;

        AdjustCamera();
    }

    void AdjustCamera()
    {
        // Find out the aspect ratio of the monitor the player is actually using
        float currentAspect = (float)Screen.width / (float)Screen.height;

        // If their monitor is narrower than 16:9 (like a square monitor)
        if (currentAspect < targetAspect)
        {
            // Calculate the exact Field of View needed to keep the left and right walls on screen
            float radAngle = initialFOV * Mathf.Deg2Rad;
            float hFovRad = 2f * Mathf.Atan(Mathf.Tan(radAngle / 2f) * targetAspect);
            float newVFovRad = 2f * Mathf.Atan(Mathf.Tan(hFovRad / 2f) / currentAspect);

            // Widen the camera lens!
            cam.fieldOfView = newVFovRad * Mathf.Rad2Deg;
        }
        else
        {
            // If their monitor is 16:9 or ultra-wide, keep the original Field of View
            cam.fieldOfView = initialFOV;
        }
    }
}