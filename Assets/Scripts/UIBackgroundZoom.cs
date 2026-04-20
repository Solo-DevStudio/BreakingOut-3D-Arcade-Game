using UnityEngine;

public class UIBackgroundZoom : MonoBehaviour
{
    [Header("Zoom Settings")]
    [Tooltip("How fast the background breathes.")]
    public float zoomSpeed = 0.1f;

    [Tooltip("How much bigger it gets. 1.1 means it grows by 10%.")]
    public float zoomMultiplier = 1.1f;

    private Vector3 originalScale;

    void Start()
    {
        // Remember the starting size of the image
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Create the smooth 0 to 1 bounce over time
        float bounce = Mathf.PingPong(Time.time * zoomSpeed, 1f);
        float smoothBounce = Mathf.SmoothStep(0f, 1f, bounce);

        // Calculate the scale (from 1x up to 1.1x)
        float currentScale = Mathf.Lerp(1f, zoomMultiplier, smoothBounce);

        // Apply it to the image
        transform.localScale = originalScale * currentScale;
    }
}