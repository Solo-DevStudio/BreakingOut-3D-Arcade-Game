using UnityEngine;

public class MainMenuCameraZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    [Tooltip("How fast the camera zooms in and out.")]
    public float zoomSpeed = 0.2f;

    [Tooltip("How much it zooms in before reversing.")]
    public float zoomAmount = 1.5f;

    private Camera cam;
    private float originalSize;

    void Start()
    {
        cam = GetComponent<Camera>();

        // Check if your camera is 2D (Orthographic) or 3D (Perspective)
        if (cam.orthographic)
        {
            originalSize = cam.orthographicSize;
        }
        else
        {
            originalSize = cam.fieldOfView;
        }
    }

    void Update()
    {
        // PingPong creates a number that bounces smoothly between 0 and 1 over time
        float bounce = Mathf.PingPong(Time.time * zoomSpeed, 1f);

        // SmoothStep curves that bounce so it eases to a stop before reversing (makes it look professional!)
        float smoothBounce = Mathf.SmoothStep(0f, 1f, bounce);

        // Calculate the new zoom level based on that smooth bounce
        float currentZoom = originalSize - (smoothBounce * zoomAmount);

        // Apply the zoom to the correct camera setting
        if (cam.orthographic)
        {
            cam.orthographicSize = currentZoom;
        }
        else
        {
            cam.fieldOfView = currentZoom;
        }
    }
}