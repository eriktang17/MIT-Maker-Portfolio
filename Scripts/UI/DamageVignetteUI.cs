using UnityEngine;
using UnityEngine.UI;

public class DamageVignetteUI : MonoBehaviour
{
    [Header("Flash Settings")]
    public float flashAlpha = 0.6f;
    public float fadeSpeed = 2f;
    public float holdTime = 0.1f;

    private Image vignetteImage;
    private float targetAlpha = 0f;
    private float currentAlpha = 0f;

    void Awake()
    {
        vignetteImage = GetComponent<Image>();

        // Ensure we start invisible
        Color c = vignetteImage.color;
        c.a = 0f;
        vignetteImage.color = c;
    }

    void Update()
    {
        currentAlpha = Mathf.Max(
            Mathf.Lerp(currentAlpha, targetAlpha, Time.deltaTime * fadeSpeed),
            targetAlpha);

        Color c = vignetteImage.color;
        c.a = currentAlpha;
        vignetteImage.color = c;
    }

    public void Flash()
    {
        targetAlpha = flashAlpha;
        CancelInvoke(nameof(FadeOut));
        Invoke(nameof(FadeOut), holdTime);
    }

    private void FadeOut()
    {
        targetAlpha = 0f;
    }
}
