using UnityEngine;

public class MenuLogic : MonoBehaviour
{
    public void QuitGame()
    {
        Debug.Log("Quit Button Pressed!");
        Application.Quit(); // This closes the actual game file
    }
}