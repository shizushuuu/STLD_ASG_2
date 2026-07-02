using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class InventoryUI : MonoBehaviour
{
    public static InventoryUI Instance;

    public GameObject inventoryPanel;

    public Image[] quickSlots;

    public Image[] inventorySlots;

    void Awake()
    {
        Instance = this;
    }

    void Update()
    {
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }

    public void UpdateInventory()
    {
        List<Item> items = Inventory.Instance.items;

        // Clear icons
        foreach (Image img in quickSlots)
            img.enabled = false;

        foreach (Image img in inventorySlots)
            img.enabled = false;

        // Fill quick slots
        for (int i = 0; i < Mathf.Min(3, items.Count, quickSlots.Length); i++)
        {
            Debug.Log("Quick slots: " + quickSlots.Length);
            Debug.Log("Inventory slots: " + inventorySlots.Length);
            Debug.Log("Items: " + items.Count);
            quickSlots[i].sprite = items[i].icon;
            quickSlots[i].enabled = true;
        }

        // Fill inventory window
        for (int i = 0; i < Mathf.Min(items.Count, inventorySlots.Length); i++)
        {
            inventorySlots[i].sprite = items[i].icon;
            inventorySlots[i].enabled = true;
        }
    }
}