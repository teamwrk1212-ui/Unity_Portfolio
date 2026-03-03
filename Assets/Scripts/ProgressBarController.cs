using UnityEngine;

public class ProgressBarMaskController : MonoBehaviour
{
    public RectTransform maskTransform; // Drag "Fill Mask" here
    public float duration = 15f;

    private float currentTime;
    private float initialHeight;

    void Start()
    {
        currentTime = duration;
        // Remember the full height of the bar at the start
        initialHeight = maskTransform.sizeDelta.y;
    }

    void Update()
    {
        if (currentTime > 0)
        {
            currentTime -= Time.deltaTime;

            // Calculate percentage (1.0 down to 0.0)
            float progress = currentTime / duration;

            // Apply new height to the mask
            maskTransform.sizeDelta = new Vector2(maskTransform.sizeDelta.x, initialHeight * progress);
        }
    }
}