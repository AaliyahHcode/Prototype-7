using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    //YoutubeVideoSimpleInventorySystem
    public Image icon;
    public void SetItem(ItemData item)
    {
        icon.sprite = item.icon;
        icon.enabled = true;
    }

    public void ClearSlot()
    {
        icon.sprite = null;
        icon.enabled = false;
    }

}
