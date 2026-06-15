using UnityEngine;

public class BackgroundAnimator : MonoBehaviour
{
    [Header("Breathing Animation")]
    public float speed = 0.5f;
    public float scaleAmount = 0.05f;

    private Vector3 originalScale;

    void Start()
    {
        originalScale = transform.localScale;
    }

    void Update()
    {
        // Sin returns -1 to 1. 
        // (Sin + 1) / 2 makes it 0 to 1.
        // This makes sure the image never shrinks below its original size to avoid showing empty screen edges.
        float normalizedSine = (Mathf.Sin(Time.time * speed) + 1f) / 2f; 
        
        float currentScale = 1f + (normalizedSine * scaleAmount);
        transform.localScale = originalScale * currentScale;
    }
}
