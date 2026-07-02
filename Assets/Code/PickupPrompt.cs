using UnityEngine;

public class PickupPrompt : MonoBehaviour
{
    public GameObject prompt;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            prompt.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
            prompt.SetActive(false);
    }
}