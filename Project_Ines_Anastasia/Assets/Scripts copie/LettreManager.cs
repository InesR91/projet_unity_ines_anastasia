using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToMainScene : MonoBehaviour
{
    public void LoadMainScene()
    {
        PlayerPrefs.SetInt("ReturnFromLetter", 1); // on garde en mémoire qu'on revient de la lettre
        SceneManager.LoadScene("SampleScene");     // charge la scène principale
    }
}