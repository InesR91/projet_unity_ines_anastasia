using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeManagerDebut : MonoBehaviour
{
    public Image fadeImage;          // Image noire plein écran
    public float fadeDuration = 1.5f;

    void Start()
    {
        // Commencer par un fondu depuis le noir
        StartCoroutine(FadeIn());
    }

    public IEnumerator FadeIn()
    {
        float t = 0f;
        Color color = fadeImage.color;
        color.a = 1f;
        fadeImage.color = color;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(1f, 0f, t / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 0f;
        fadeImage.color = color;
        fadeImage.raycastTarget = false; // Ignore les clics
    }

    public IEnumerator FadeOut()
    {
        float t = 0f;
        Color color = fadeImage.color;
        fadeImage.raycastTarget = true;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, t / fadeDuration);
            fadeImage.color = color;
            yield return null;
        }

        color.a = 1f;
        fadeImage.color = color;
    }
}
