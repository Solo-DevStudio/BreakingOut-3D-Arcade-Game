using UnityEngine;

[ExecuteInEditMode] // This lets the script work in the editor before you even hit Play!
public class LockHorizontalCamera : MonoBehaviour
{
    [Tooltip("Adjust this until your left and right walls fit perfectly.")]
    public float targetHorizontalFOV = 60f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
    }

    void Update()
    {
        if (cam == null) cam = GetComponent<Camera>();

        // Find the player's current monitor shape
        float currentAspect = (float)Screen.width / (float)Screen.height;

        // Force the camera to calculate the perfect vertical height to keep the width exactly the same!
        cam.fieldOfView = Camera.HorizontalToVerticalFieldOfView(targetHorizontalFOV, currentAspect);
    }
}