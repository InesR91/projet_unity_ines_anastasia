using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger1 : MonoBehaviour
{
    [Header("Exact scene file names (as in Build Settings)")]
    public string sceneYes = "SampleSceneHappy";
    public string sceneNo = "SampleScene";

    public void LoadYes()
    {
        PlayerPrefs.SetInt("CHOICE_YES", 1);
        SceneManager.LoadScene(sceneYes);
    }

    public void LoadNo()
    {
        PlayerPrefs.SetInt("CHOICE_YES", 0);
        SceneManager.LoadScene(sceneNo);
    }
}
