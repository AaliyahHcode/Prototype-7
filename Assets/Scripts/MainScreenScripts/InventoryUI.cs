using UnityEngine;

public class InventoryUI : MonoBehaviour
{
    //YoutubeVideoSimpleInventoryUI
    public InventoryScript inventory;
    public InventorySlot[] slots;

    void Update()
    {
        RefreshSlots();
    }

    void RefreshSlots()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if(i < inventory.items.Count)
            {
                slots[i].SetItem(inventory.items[i]);
            }
            else
            {
                slots[i].ClearSlot();
            }
        }
    }
}
