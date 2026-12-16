using UnityEngine;
using System.Collections.Generic;

public class InventoryScript : MonoBehaviour
{
 
    public int maxInventorysize = 5;
    public List<ItemData> items  //= new List<ItemData>(); //currentinventory //changed for the fightscene and mainscene to have a connected inventory
    {
        get { return GameState.inBag; }
    } 

    
    public bool AddItem(ItemData item)
    {
        if(items == null)
        {
            Debug.Log("No assigned item :/");
            return false;
        }
        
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
