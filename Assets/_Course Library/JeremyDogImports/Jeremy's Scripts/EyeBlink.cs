
using UnityEngine;
using System.Collections;

public class EyeBlink : MonoBehaviour
{
    [Header("Eye Materials")]
    public Renderer leftEyeRenderer;
    public Renderer rightEyeRenderer;

    [Header("Blink Interval")]
    public float blinkIntervalMin = 2f;
    public float blinkIntervalMax = 5f;

    [Header("Blink Duration")]
    public float blinkDurationMin = 0.12f;
    public float blinkDurationMax = 0.2f;

    private Material leftEyeMaterial;
    private Material rightEyeMaterial;

    private Color openColor = Color.white;
    private Color closedColor = Color.black;

    private float blinkTimer;
    private float nextBlinkTime;

    private static readonly int BaseColorID =
        Shader.PropertyToID("_BaseColor");

    void Start()
    {
        if (leftEyeRenderer != null)
            leftEyeMaterial = leftEyeRenderer.material;

        if (rightEyeRenderer != null)
            rightEyeMaterial = rightEyeRenderer.material;

        ScheduleNextBlink();
    }

    void Update()
    {
        blinkTimer += Time.deltaTime;

        if (blinkTimer >= nextBlinkTime)
        {
            blinkTimer = 0f;
            StartCoroutine(Blink());
            ScheduleNextBlink();
        }
    }

    void ScheduleNextBlink()
    {
        nextBlinkTime = Random.Range(
            blinkIntervalMin,
            blinkIntervalMax
        );
    }

    IEnumerator Blink()
    {
        // Randomize the duration of this blink
        float blinkDuration = Random.Range(
            blinkDurationMin,
            blinkDurationMax
        );

        float halfDuration = blinkDuration / 2f;
        float timer = 0f;

        // Close eyes
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / halfDuration);

            SetEyeColor(Color.Lerp(openColor, closedColor, t));

            yield return null;
        }

        timer = 0f;

        // Open eyes
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / halfDuration);

            SetEyeColor(Color.Lerp(closedColor, openColor, t));

            yield return null;
        }

        SetEyeColor(openColor);
    }

    void SetEyeColor(Color color)
    {
        if (leftEyeMaterial != null)
            leftEyeMaterial.SetColor(BaseColorID, color);

        if (rightEyeMaterial != null)
            rightEyeMaterial.SetColor(BaseColorID, color);
    }
}
