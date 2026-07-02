using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerPickup : MonoBehaviour
{
    public Camera playerCamera;
    public float pickupDistance = 4f;
    public TextMeshProUGUI pickupPrompt;

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, pickupDistance))
        {
            Debug.Log("Hit: " + hit.collider.name);

            Item item = hit.collider.GetComponent<Item>();

            if (item != null)
            {
                Debug.Log("Item found!");

                pickupPrompt.gameObject.SetActive(true);

                if (Keyboard.current.eKey.wasPressedThisFrame)
                {
                    Debug.Log("Picking up!");
                    Inventory.Instance.AddItem(item);
                }

                return;
            }
        }

        pickupPrompt.gameObject.SetActive(false);
    }
}