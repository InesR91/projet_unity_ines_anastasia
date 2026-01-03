using UnityEngine;
using TMPro; // si tu utilises TextMeshPro
using System.Collections;


public class ThoughtBubble : MonoBehaviour
{
    public TextMeshProUGUI thoughtText;
    public float displayTime = 5f;

    private void Start()
    {
        thoughtText.gameObject.SetActive(false); // cache au début
    }

    public void ShowThought(string message)
    {
        StopAllCoroutines();
        StartCoroutine(ShowThoughtCoroutine(message));
    }

    private IEnumerator ShowThoughtCoroutine(string message)
    {
        thoughtText.text = message;
        thoughtText.gameObject.SetActive(true);
        yield return new WaitForSeconds(displayTime);
        thoughtText.gameObject.SetActive(false);
    }
    public void HideThought()
    {
        // Cache le texte
        if (thoughtText != null)
            thoughtText.gameObject.SetActive(false);
    }
}
