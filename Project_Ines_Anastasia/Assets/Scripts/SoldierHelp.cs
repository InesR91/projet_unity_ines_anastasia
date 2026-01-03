using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class SoldierHelp : MonoBehaviour
{
    public TextMeshProUGUI helpText;
    public float helpDuration = 4f;
    public float failTextDuration = 2f; // temps pour afficher le message avant de changer de scène
    public AudioSource soldierAudio;

    private bool isHelping = false;
    private float timer = 0f;
    private Animator playerAnim;

    void Start()
    {
        this.enabled = false; // script désactivé au départ
    }

    void Update()
    {
        if (!isHelping && Input.GetKeyDown(KeyCode.E))
        {
            StartHelping();
        }

        if (isHelping)
        {
            timer += Time.deltaTime;
            if (timer >= helpDuration)
            {
                StopHelping();
            }
        }
    }

    void StartHelping()
    {
        isHelping = true;
        timer = 0f;

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var move = player.GetComponent<PlayerMovementRotation>();
            if (move != null) move.enabled = false;

            playerAnim = player.GetComponent<Animator>();
            if (playerAnim != null)
            {
                playerAnim.Play("CPR"); // force le clip CPR
            }
        }

        if (helpText != null) helpText.text = "Réanimation en cours...";
        if (soldierAudio != null) soldierAudio.Play();
    }

    void StopHelping()
    {
        isHelping = false;

        // Mettre le joueur en Idle
        if (playerAnim != null)
            playerAnim.Play("Idle");

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            var move = player.GetComponent<PlayerMovementRotation>();
            if (move != null) move.enabled = true;
        }

        // Afficher le texte d'échec
        if (helpText != null)
            helpText.text = "Vous n'avez pas réussi à réanimer le soldat !";

        // Attendre quelques secondes puis changer de scène
        Invoke(nameof(EndCrisis), failTextDuration);
    }

    void EndCrisis()
    {
        PlayerPrefs.SetInt("ReturnSpawnID", 2);
        PlayerPrefs.SetInt("ReturnFromHallucination", 1);
        SceneManager.LoadScene("Exterieur_Scene");
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            this.enabled = true;
            if (helpText != null) helpText.text = "Appuie sur E pour aider";
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (helpText != null) helpText.text = "";
            this.enabled = false;
        }
    }
}
