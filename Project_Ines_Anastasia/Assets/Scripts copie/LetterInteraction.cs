using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonTrigger : MonoBehaviour
{
    public GameObject buttonUI; // Le bouton à afficher

    private void Start()
    {
        if (buttonUI != null)
            buttonUI.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (buttonUI != null)
                buttonUI.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (buttonUI != null)
                buttonUI.SetActive(false);
        }
    }

    // Méthode simple à connecter dans l'inspecteur
    public void LoadLettreScene()
    {
        SceneManager.LoadScene("LettreScene");
    }
}
