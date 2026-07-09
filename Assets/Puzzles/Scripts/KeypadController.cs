using UnityEngine;
using TMPro;

public class KeypadController : MonoBehaviour
{
    [Header("UI Display")]
    public TextMeshProUGUI screenText; // Drag your 'Code_Display_Text' here

    [Header("Crosshair Settings")]
    public GameObject crosshairUI; // Drag your 'Crosshair' UI image here

    [Header("Settings")]
    public string correctCode = "0593"; // Set your password code
    public GameObject doorToOpen; // Drag your Door Hinge here

    private string currentInput = "";
    private bool isUnlocked = false;
    private MonoBehaviour playerMovement;

    void Start()
    {
        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            playerMovement = playerObj.GetComponent<MonoBehaviour>();
        }
    }

    void Update()
    {
        // Pressing Escape exits the keypad layout safely
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            CloseKeypad();
        }
    }

    public void OpenKeypad()
    {
        currentInput = "";
        if (screenText != null) screenText.text = "ENTER CODE";
        gameObject.SetActive(true);

        // ISSUE 3: Disable crosshair when typing
        if (crosshairUI != null) crosshairUI.SetActive(false);

        if (playerMovement != null) playerMovement.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // LINK THIS TO NUMBERS 1-9 and 0
    public void PressNumber(string number)
    {
        if (isUnlocked) return;

        if (screenText.text == "ENTER CODE" || screenText.text == "ERROR")
        {
            screenText.text = "";
        }

        if (currentInput.Length < 10)
        {
            currentInput += number;
            screenText.text = currentInput; // ISSUE 1 FIX: Forces text update dynamically
        }
    }

    // LINK THIS TO YOUR 'X' (REMOVE) BUTTON
    public void PressRemove()
    {
        if (isUnlocked || currentInput.Length == 0) return;

        currentInput = currentInput.Substring(0, currentInput.Length - 1);
        screenText.text = currentInput;

        if (currentInput.Length == 0)
        {
            screenText.text = "ENTER CODE";
        }
    }

    // LINK THIS TO YOUR 'OK' (SUBMIT) BUTTON
    public void PressSubmit()
    {
        if (isUnlocked) return;

        if (currentInput == correctCode)
        {
            screenText.text = "CORRECT";
            isUnlocked = true;
            
            if (doorToOpen != null)
            {
                doorToOpen.transform.Rotate(Vector3.up, 90f);
            }
            
            Invoke("CloseKeypad", 1.0f);
        }
        else
        {
            screenText.text = "ERROR";
            currentInput = ""; 
        }
    }

    public void CloseKeypad()
    {
        gameObject.SetActive(false);

        // ISSUE 3: Re-enable crosshair when leaving the system menu
        if (crosshairUI != null) crosshairUI.SetActive(true);

        if (playerMovement != null) playerMovement.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}