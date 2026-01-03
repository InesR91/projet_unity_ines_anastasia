using UnityEngine;
using UnityEngine.SceneManagement;

public class BackToAppartment : MonoBehaviour
{
    public string sceneToLoad = "SampleScene";
    public Transform player; // à assigner dans l'inspector

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}

