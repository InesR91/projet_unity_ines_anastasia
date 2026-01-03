using UnityEngine;

public class WarSpawnManager : MonoBehaviour
{
    public Transform[] spawnPoints; // Tous les points de spawn pour chaque crise
    public GameObject player;       // Ton joueur

    void Start()
    {
        int crisisID = PlayerPrefs.GetInt("WarCrisisID", 0);
        int spawnIndex = PlayerPrefs.GetInt("WarSpawnIndex", 0);

        // Placer le joueur au bon spawn
        if (spawnIndex >= 0 && spawnIndex < spawnPoints.Length && player != null)
        {
            player.transform.position = spawnPoints[spawnIndex].position;
            player.transform.rotation = spawnPoints[spawnIndex].rotation;
        }

        // Activer uniquement la crise correspondant au ID
        WarCrisisManager crisisManager = FindObjectOfType<WarCrisisManager>();
        if (crisisManager != null)
        {
            crisisManager.ActivateCrisis(crisisID);
        }
    }
}
