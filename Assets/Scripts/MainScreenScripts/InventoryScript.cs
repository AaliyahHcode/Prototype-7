using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class InventoryScript : MonoBehaviour
{
    [Header ("Testing if it works")]
    public ItemData fruit;
    public ItemData wood;
    public ItemData coin;
    public ItemData water;
    public ItemData weapon;

    public int maxInventorysize = 5;
    public List<ItemData> items = new List<ItemData>(); //currentinventory

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            AddItem(fruit);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            AddItem(wood);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            AddItem(coin);
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            AddItem(water);
        }
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            AddItem(weapon);
        }
    }
    public bool AddItem(ItemData item)
    {
        if (items.Count >= maxInventorysize)
        {
            Debug.Log("Full Inventory");
            return false;
        }
            

        items.Add(item);
        Debug.Log("Added " + item.itemName);
        return true;
    }

    public void RemoveItem(ItemData item)
    {
        items.Remove(item);
    }

    public void RemoveOne(int slot)
    {
        if (slot < 0 || slot >= items.Count)
            return;
        Debug.Log("Removed " + items[slot].itemName);
        items.RemoveAt(slot);
    }

}
