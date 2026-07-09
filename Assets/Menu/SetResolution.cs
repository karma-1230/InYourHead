using UnityEngine;

public class SetResolution1 : MonoBehaviour // Make sure this matches your file name!
{
    // It MUST say 'public void' and have '(int index)' for it to show up
    public void SetResolution(int index)
    {
        if (index == 0) Screen.SetResolution(3840, 2160, true);
        if (index == 1) Screen.SetResolution(1920, 1080, true);
        if (index == 2) Screen.SetResolution(1280, 720, true);
        
        Debug.Log("Resolution changed to: " + index);
    }
}