using UnityEngine;
using System.Collections;

public class RestorePortalPosition : MonoBehaviour
{
    public string playerTag = "Player";

    void Start()
    {
        StartCoroutine(WaitAndRestore());
    }

    IEnumerator WaitAndRestore()
    {
        GameObject player = null;

        // Attendre que le joueur existe
        while (player == null)
        {
            player = GameObject.FindGameObjectWithTag(playerTag);
            yield return null;
        }

        yield return new WaitForEndOfFrame();

        // 🔴 PRIORITÉ : retour depuis hallucination 3
        if (PlayerPrefs.HasKey("ReturnPosX"))
        {
            Vector3 pos = new Vector3(
                PlayerPrefs.GetFloat("ReturnPosX"),
                PlayerPrefs.GetFloat("ReturnPosY"),
                PlayerPrefs.GetFloat("ReturnPosZ")
            );

            float rotY = PlayerPrefs.GetFloat("ReturnRotY");

            player.transform.position = pos;
            player.transform.rotation = Quaternion.Euler(0f, rotY, 0f);

            // Nettoyage (important)
            PlayerPrefs.DeleteKey("ReturnPosX");
            PlayerPrefs.DeleteKey("ReturnPosY");
            PlayerPrefs.DeleteKey("ReturnPosZ");
            PlayerPrefs.DeleteKey("ReturnRotY");

            yield break;
        }

        // 🟡 SINON : hallucination 1 (ancien système)
        if (PortalMemory.hasSavedPosition)
        {
            Vector3 pos = PortalMemory.savedReturnPosition;
            pos.y = 0.2f;
            player.transform.position = pos;
        }
    }
}
