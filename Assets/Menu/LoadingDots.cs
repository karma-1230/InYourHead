using UnityEngine;
using TMPro;
using System.Collections;

public class LoadingDots : MonoBehaviour
{
    TMP_Text text;

    void Start()
    {
        text = GetComponent<TMP_Text>();
        StartCoroutine(Animate());
    }

    IEnumerator Animate()
    {
        while (true)
        {
            text.text = "Loading.";
            yield return new WaitForSeconds(0.3f);

            text.text = "Loading..";
            yield return new WaitForSeconds(0.3f);

            text.text = "Loading...";
            yield return new WaitForSeconds(0.3f);
        }
    }
}