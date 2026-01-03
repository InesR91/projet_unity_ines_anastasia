using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

public class HeartbeatQTE : MonoBehaviour
{
    public StressManager stressManager;
    public float decreasePerPress = 30f;
    public string returnScene = "SampleScene";

    public TextMeshProUGUI rhythmIndicator; // Texte visuel qui dit quand appuyer
    public float beatInterval = 1f; // Temps entre chaque battement
    public float inputWindow = 0.5f; // Durée pendant laquelle on peut appuyer

    private float beatTimer = 0f;
    private bool canPress = false;

    public float delayBeforeQTE = 4f; // ⏳ délai avant de commencer les QTE
    private float delayTimer = 0f;
    private bool qteActive = false;

    public UnityEngine.UI.Image redFlashImage; // image rouge à faire clignoter

    [Header("Thoughts")]
    public TextMeshProUGUI thoughtText;
    public float thoughtShowDuration = 2f;
    public float thoughtPauseDuration = 3f;



    void Start()
    {
        if (rhythmIndicator != null)
            rhythmIndicator.text = "";

        if (redFlashImage != null)
            redFlashImage.enabled = false;

        if (stressManager != null)
            stressManager.currentStress = stressManager.maxStress;

        if (thoughtText != null)
            StartCoroutine(ThoughtLoop()); // ✅ EXACTEMENT comme crise 3
    }


    void Update()
    {
        // Phase d'attente avant les QTE
        if (!qteActive)
        {
            delayTimer += Time.deltaTime;
            if (delayTimer >= delayBeforeQTE)
            {
                qteActive = true;
            }
            return; // ⛔ Ne continue pas tant que les QTE ne sont pas actives
        }

        // Augmentation douce du stress (optionnel ici ou à déplacer dans StressManager)
        if (stressManager != null)
        {
            stressManager.currentStress += 0.5f * Time.deltaTime; // montée douce continue
            stressManager.currentStress = Mathf.Clamp(stressManager.currentStress, 0, stressManager.maxStress);
        }

        beatTimer += Time.deltaTime;

        if (beatTimer >= beatInterval)
        {
            canPress = true;
            beatTimer = 0f;

            beatInterval = Random.Range(0.3f, 1f);

            if (rhythmIndicator != null)
                rhythmIndicator.text = "APPUIE !";

            if (redFlashImage != null)
                redFlashImage.enabled = true;

            Invoke(nameof(HideIndicator), inputWindow);
        }


        if (Input.GetKeyDown(KeyCode.Space) && canPress)
        {
            stressManager.currentStress -= decreasePerPress;
            stressManager.currentStress = Mathf.Clamp(stressManager.currentStress, 0, stressManager.maxStress);
            canPress = false;

            if (stressManager.currentStress <= 0)
            {
                PlayerPrefs.SetInt("ReturnFromWar", 1);
                SceneManager.LoadScene("SampleScene");
            }
        }
    }

    void HideIndicator()
    {
        canPress = false;

        if (rhythmIndicator != null)
            rhythmIndicator.text = "";

        if (redFlashImage != null)
            redFlashImage.enabled = false;
    }

    private IEnumerator ThoughtLoop()
    {
        while (true)
        {
            if (thoughtText != null)
            {
                thoughtText.text = "Oh non, je ne veux pas revivre ça...";
                thoughtText.gameObject.SetActive(true);

                yield return new WaitForSeconds(thoughtShowDuration);

                thoughtText.gameObject.SetActive(false);

                yield return new WaitForSeconds(thoughtPauseDuration);
            }
            else
            {
                yield return null;
            }
        }
    }


}
