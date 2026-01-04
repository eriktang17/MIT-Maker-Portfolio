using UnityEngine;
using TMPro;
using System.Collections;

public class AbilityPopUpUI : MonoBehaviour
{
    public static AbilityPopUpUI Instance;

    [Header("UI References")]
    [SerializeField] private GameObject panel;          // The DialoguePanel
    [SerializeField] private TextMeshProUGUI textField0; // The DialogueText
    [SerializeField] private TextMeshProUGUI textField1; // The DialogueText

    [Header("Spear")]
    [TextArea(3, 10)]
    public string primaryText;
    [TextArea(3, 10)]
    public string secondaryText;

    public float duration = 3f;
    private float startTime;

    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.5f;

    private bool active;

    void Awake()
    {
        active = false;
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        Instance = this;
        Hide();
    }

    public void Spear() {
        if (panel != null) panel.SetActive(true);
        if (textField0 != null) textField0.text = primaryText;
        if (textField1 != null) textField1.text = secondaryText;
        FadeIn();
        active = true;
        startTime = Time.time;
    }

    public void FadeIn()
    {
        if (panel != null) panel.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(Fade(0f, 1f));
    }

    public void FadeOut()
    {
        StopAllCoroutines();
        StartCoroutine(Fade(1f, 0f));
    }

    private IEnumerator Fade(float start, float end)
    {
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            float normalized = t / fadeDuration;
            canvasGroup.alpha = Mathf.Lerp(start, end, normalized);
            yield return null;
        }

        canvasGroup.alpha = end;
        if (end == 0){
            Hide();
        }
    }

    void Update() {
        if (Time.time - startTime > duration && active) {
            FadeOut();
            active = false;
        }
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
    }
}