using UnityEngine;

public class TownInternalNPC : MonoBehaviour
{
    [TextArea(3, 10)]
    public string[] dialogueLines;

    private int currentLineIndex = 0;
    private bool playerInRange = false;
    private bool obtainedSpear = false;

    void Awake() {
        obtainedSpear = GameManager.Instance.hasSpear;
    }
    private void OnEnable()
    {
        // Subscribe to the same event your room transition uses
        PlayerMovement.OnInteractPressed += OnInteractPressed;
    }

    private void OnDisable()
    {
        // Always unsubscribe!
        PlayerMovement.OnInteractPressed -= OnInteractPressed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            currentLineIndex = 0;

            // Hide dialogue when you walk away
            if (DialogueUI.Instance != null)
            {
                DialogueUI.Instance.Hide();
            }
        }
    }

    private void OnInteractPressed()
    {
        // Only react if the player is inside the trigger
        if (!playerInRange) return;
        if (dialogueLines == null || dialogueLines.Length == 0) return;
        if (DialogueUI.Instance == null) return;
        if (obtainedSpear) return;
        
        if (currentLineIndex >= dialogueLines.Length)
        {

            DialogueUI.Instance.Hide();
            currentLineIndex = 0;
            obtainedSpear = true;
            GameManager.Instance.ObtainedSpear();
            AbilityPopUpUI.Instance.Spear();
            return;
        }

        // Show current line
        DialogueUI.Instance.Show(dialogueLines[currentLineIndex]);

        // Advance to next line
        currentLineIndex++;

        // When we go past the last line, close and reset   
    }

    void Update() {

    }
}
