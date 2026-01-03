using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class StressManager : MonoBehaviour
{
    [Header("--- UI ---")]
    public Slider stressSlider;
    public Text stressBarTitle;

    [Header("--- AUDIO ---")]
    public AudioSource coffeeMachineSound;

    [Header("--- STRESS ---")]
    public bool stressIncreaseEnabled = true;
    public float maxStress = 100f;
    public float currentStress = 0f;

    public float baseStressGain = 1f;
    public float mediumNoiseThreshold = 0.2f;
    public float highNoiseThreshold = 0.5f;

    public float mediumStressGain = 5f;
    public float highStressGain = 10f;

    public float stressDecreaseSpeed = 3f;
    public float calmDownSpeed = 50f;

    [Header("--- SCENES ---")]
    [SerializeField] private string warSceneName = "WarScene";
    [SerializeField] private string citySceneName = "Exterieur_Scene";
    [SerializeField] private string psySceneName = "PsyScene";


    private bool isRelaxing = false;
    private bool isTriggered = false;
    private bool isHallucination3Active = false;
    private bool hallucinationTriggered = false;

    void Start()
    {
        int crisisID = PlayerPrefs.GetInt("WarCrisisID", 0);
        string currentScene = SceneManager.GetActiveScene().name;

        isHallucination3Active = (currentScene == warSceneName && crisisID == 3);

        // --- LOGIQUE DE RETOUR ---

        // Cas 1 : Retour Café / SampleScene
        if (PlayerPrefs.GetInt("ReturnFromHallucination", 0) == 1 && currentScene != psySceneName && currentScene != citySceneName)
        {
            currentStress = 0f;
        }

        // Cas 2 : Retour Psy (Hallu 3)
        if (currentScene == psySceneName && PlayerPrefs.GetInt("ReturnedFromHallucination3", 0) == 1)
        {
            currentStress = 0f;
            baseStressGain = 0.05f;
            mediumStressGain = 0.1f;
            highStressGain = 0.2f;
        }

        // Cas 3 : NOUVEAU - Retour Ville (Hallu 2)
        if (currentScene == citySceneName && PlayerPrefs.GetInt("ReturnedFromHallucination2", 0) == 1)
        {
            currentStress = 0f;
            // On bloque ou réduit le stress pour ne pas que l'event reparte
            stressIncreaseEnabled = false;
            Debug.Log("✅ Retour de l'Hallu 2 : Stress désactivé en ville.");
        }

        stressSlider.maxValue = maxStress;
        stressSlider.value = currentStress;
    }

    void Update()
    {
        // Limite de stress selon la scène
        float maxStressThisScene = maxStress;
        if (SceneManager.GetActiveScene().name == psySceneName)
            maxStressThisScene = 99f;

        // HALLUCINATION 3 (calmer le stress dans la WarScene)
        if (isHallucination3Active)
        {
            if (Input.GetKey(KeyCode.Space))
                currentStress -= calmDownSpeed * Time.deltaTime;

            currentStress = Mathf.Clamp(currentStress, 0f, maxStressThisScene);
            stressSlider.value = currentStress;

            if (currentStress <= 0f)
            {
                PlayerPrefs.SetInt("ReturnSpawnID", 3);
                PlayerPrefs.SetInt("ReturnFromHallucination", 1);
                PlayerPrefs.SetInt("ReturnedFromHallucination3", 1); // Marqueur pour la porte
                PlayerPrefs.SetInt("WarCrisisID", 0); // Reset l'ID pour sortir du mode war
                SceneManager.LoadScene(psySceneName);
            }
            return;
        }

        // Déclenchement Hallu 3 (seulement si pas déjà fait)
        if (SceneManager.GetActiveScene().name == psySceneName && !hallucinationTriggered && currentStress >= 99f)
        {
            if (PlayerPrefs.GetInt("ReturnedFromHallucination3", 0) == 0)
            {
                TriggerHallucination3();
            }
        }

        // CAFÉ / détente
        if (isRelaxing && coffeeMachineSound != null && coffeeMachineSound.isPlaying)
        {
            currentStress -= stressDecreaseSpeed * Time.deltaTime;
        }
        else if (stressIncreaseEnabled)
        {
            float noise = GetAudioLoudness();
            float stressGain = baseStressGain;

            if (noise > highNoiseThreshold)
                stressGain = highStressGain;
            else if (noise > mediumNoiseThreshold)
                stressGain = mediumStressGain;

            currentStress += stressGain * Time.deltaTime;
        }

        currentStress = Mathf.Clamp(currentStress, 0f, maxStressThisScene);
        stressSlider.value = currentStress;
        // --- STRESS MAX → DÉCLENCHEMENT DYNAMIQUE ---
        if (currentStress >= maxStress && !isTriggered && SceneManager.GetActiveScene().name != warSceneName)
        {
            isTriggered = true;
            string currentScene = SceneManager.GetActiveScene().name;

            // On définit quelle hallucination lancer selon la scène
            if (currentScene == citySceneName)
            {
                // Hallucination 2 pour la ville
                PlayerPrefs.SetInt("WarCrisisID", 2);
                PlayerPrefs.SetInt("WarSpawnIndex", 1);
                Debug.Log("🏙️ Hallu 2 (Ville) détectée par StressManager");
            }
            else if (currentScene == psySceneName)
            {
                // Hallu 3 pour le psy (sécurité si pas déclenché par TriggerHallucination3)
                PlayerPrefs.SetInt("WarCrisisID", 3);
                PlayerPrefs.SetInt("WarSpawnIndex", 2);
            }
            else
            {
                // Hallucination 1 par défaut (SampleScene / Café)
                PlayerPrefs.SetInt("WarCrisisID", 1);
                PlayerPrefs.SetInt("WarSpawnIndex", 0);
                Debug.Log("☕ Hallu 1 (Défaut) détectée par StressManager");
            }

            StartCoroutine(StartCrisis());
        }
    }

    void TriggerHallucination3()
    {
        hallucinationTriggered = true;
        PlayerPrefs.SetInt("WarCrisisID", 3);
        PlayerPrefs.SetInt("WarSpawnIndex", 2);
        Debug.Log("🔹 Hallucination 3 déclenchée !");
        SceneManager.LoadScene(warSceneName);
    }

    float GetAudioLoudness()
    {
        float total = 0f;
        AudioSource[] sources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource src in sources)
        {
            if (src.isPlaying && src.clip != null)
                total += src.volume;
        }
        return sources.Length > 0 ? Mathf.Clamp01(total / sources.Length) : 0f;
    }

    public void StartCoffeeMaking() => isRelaxing = true;
    public void StopCoffeeMaking() => isRelaxing = false;

    IEnumerator StartCrisis()
    {
        FadeManager fade = FindObjectOfType<FadeManager>();
        if (fade != null)
            yield return fade.FadeOut();

        SceneManager.LoadScene(warSceneName);
    }
}