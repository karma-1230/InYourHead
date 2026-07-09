using UnityEngine;
using TMPro;

public class SimpleNote : MonoBehaviour
{
    [Header("UI Prompts")]
    public TextMeshProUGUI floatingPromptText; // The "[E] Read Note" text over the object

    [Header("Global Note Canvas UI Links")]
    public GameObject noteCanvasPanel;       // ONE panel shared by all notes
    public TextMeshProUGUI noteTextDisplay;   // ONE text field shared by all notes

    [Header("This Note's Unique Content")]
    [TextArea(4, 10)]
    public string uniqueClueText = "Type your puzzle hint here for this specific note.";

    private bool isReading = false;

    void Start()
    {
        if (floatingPromptText != null) floatingPromptText.gameObject.SetActive(false);
    }

    public void ShowPrompt()
    {
        if (!isReading && floatingPromptText != null) floatingPromptText.gameObject.SetActive(true);
    }

    public void HidePrompt()
    {
        if (floatingPromptText != null) floatingPromptText.gameObject.SetActive(false);
    }

    public void Interact(PlayerInventory playerInv, PlayerInteraction playerUI)
    {
        if (noteCanvasPanel == null || noteTextDisplay == null) return;

        if (!isReading)
        {
            // 1. Stuff this note's unique text into the shared UI screen
            noteTextDisplay.text = uniqueClueText;

            // 2. Open the UI panel
            noteCanvasPanel.SetActive(true);
            if (floatingPromptText != null) floatingPromptText.gameObject.SetActive(false);
            isReading = true;

            Time.timeScale = 0f; // Pause the horror while reading
        }
        else
        {
            // Close the screen
            noteCanvasPanel.SetActive(false);
            isReading = false;

            Time.timeScale = 1f; // Resume game
        }
    }
}