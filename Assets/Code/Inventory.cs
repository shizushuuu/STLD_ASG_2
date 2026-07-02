using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    public static Inventory Instance;

    public List<Item> items = new List<Item>();

    public int maxItems = 20;

    void Awake()
    {
        Instance = this;
    }

    public void AddItem(Item item)
    {
        if (items.Count >= maxItems)
        {
            Debug.Log("Inventory Full");
            return;
        }

        items.Add(item);

        InventoryUI.Instance.UpdateInventory();

        Destroy(item.gameObject);
    }
}
