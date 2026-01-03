using UnityEngine;

public class ThoughtTrigger : MonoBehaviour
{
    public string message = "Ah, j'ai reçu une lettre. Je devrais la lire...";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Assure-toi que ton personnage a le tag "Player"
        {
            ThoughtBubble thoughtBubble = other.GetComponent<ThoughtBubble>();
            if (thoughtBubble != null)
            {
                thoughtBubble.ShowThought(message);
            }
        }
    }
}
