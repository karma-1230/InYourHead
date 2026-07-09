using UnityEngine;
using UnityEngine.UI; // Make sure this is at the top!

public class Audio : MonoBehaviour 
{
    // This creates a slot in the Inspector where we will drop our MusicManager
    public AudioSource bgm; 

    // This function will be called by the Slider
    public void SetVolume(float volume)
    {
        bgm.volume = volume;
    }
}