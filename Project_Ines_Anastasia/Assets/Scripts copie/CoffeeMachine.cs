using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class CoffeeMachine : MonoBehaviour
{
    public GameObject coffeeButtonUI;
    public AudioSource coffeeSound;
    public GameObject coffeeCup;

    public StressManager stressManager; // 👉 à assigner dans l'inspecteur

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            coffeeButtonUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            coffeeButtonUI.SetActive(false);
        }
    }

    public void MakeCoffee()
    {
        if (coffeeSound != null)
        {
            coffeeSound.Play();

            if (stressManager != null)
            {
                stressManager.StartCoffeeMaking(); // ✅ Commence à réduire le stress
            }

            StartCoroutine(ShowCoffeeAfterSound());
        }

        coffeeButtonUI.SetActive(false);
    }

    IEnumerator ShowCoffeeAfterSound()
    {
        yield return new WaitForSeconds(coffeeSound.clip.length);

        if (stressManager != null)
        {
            stressManager.StopCoffeeMaking(); // ✅ Arrête la réduction du stress
        }

        if (coffeeCup != null)
        {
            coffeeCup.SetActive(true);
        }
    }
}
