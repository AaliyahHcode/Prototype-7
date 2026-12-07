using UnityEngine;

public class ResourceRequest : MonoBehaviour
{
    public ItemData itemreward;
    public bool equipBucket;
    public void Gather (InventoryScript inventory, PlayerScript player)
    {
        if  (inventory.AddItem(itemreward))
        {
            if (equipBucket)
            {
                player.EquipBucket();
            }
        }
        Debug.Log("Collected" + itemreward.itemName);
    }
    
}
