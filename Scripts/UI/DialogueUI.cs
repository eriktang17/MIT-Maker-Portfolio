using UnityEngine;
using TMPro;
using System.Collections;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance;

    [Header("UI References")]
    [SerializeField] private GameObject panel;          // The DialoguePanel
    [SerializeField] private TextMeshProUGUI textField; // The DialogueText

    [Header("Typewriter Settings")]
    [SerializeField] private float charsPerSecond = 50f;

    private Coroutine typeRoutine;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Hide();
    }

    public void Show(string text)
    {
        panel.SetActive(true);

        // Stop previous typing if still running
        if (typeRoutine != null)
            StopCoroutine(typeRoutine);

        typeRoutine = StartCoroutine(TypeText(text));
    }

    public void Hide()
    {
        panel.SetActive(false);

        // Optional: stop typing on hide
        if (typeRoutine != null)
            StopCoroutine(typeRoutine);
    }

    private IEnumerator TypeText(string text)
    {
        textField.text = text;
        textField.maxVisibleCharacters = 0;

        float delay = 1f / charsPerSecond;
        int total = text.Length;

        for (int i = 0; i <= total; i++)
        {
            textField.maxVisibleCharacters = i;
            yield return new WaitForSeconds(delay);
        }

        typeRoutine = null;
    }

    // Optional: skip to full line instantly
    public void RevealInstantly()
    {
        if (typeRoutine != null)
        {
            StopCoroutine(typeRoutine);
            typeRoutine = null;
        }

        textField.maxVisibleCharacters = textField.text.Length;
    }
}
