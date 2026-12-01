using UnityEngine;

public class PixelGlowPulse : MonoBehaviour
{
    [Header("Glow Color")]
    public Color glowColor = Color.white;

    [Header("Pulse")]
    [Range(0.1f, 5f)]
    public float pulseSpeed = 1.5f;

    [Range(0f, 1f)]
    public float minIntensity = 0.7f;

    [Range(0f, 2f)]
    public float maxIntensity = 1.2f;

    [Header("Scale Pulse")]
    public bool enableScalePulse = true;

    [Range(0f, 0.1f)]
    public float scaleAmount = 0.02f;

    private SpriteRenderer spriteRenderer;
    private Vector3 originalScale;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalScale = transform.localScale;

        if (spriteRenderer == null)
        {
            Debug.LogError("PixelGlowPulse requires a SpriteRenderer!");
        }
    }

    void Update()
    {
        if (spriteRenderer == null)
            return;

        // Smooth pulse: 0 ? 1 ? 0
        float pulse =
            (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f;

        // Glow intensity
        float intensity =
            Mathf.Lerp(minIntensity, maxIntensity, pulse);

        Color finalColor = glowColor * intensity;

        // Keep original alpha
        finalColor.a = glowColor.a;

        spriteRenderer.color = finalColor;

        // Small breathing effect
        if (enableScalePulse)
        {
            float scale =
                Mathf.Lerp(
                    1f - scaleAmount,
                    1f + scaleAmount,
                    pulse
                );

            transform.localScale =
                originalScale * scale;
        }
    }
}