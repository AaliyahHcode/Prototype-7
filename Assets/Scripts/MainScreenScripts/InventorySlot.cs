using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    //YoutubeVideoSimpleInventorySystem
    public Image icon;
    public InventoryScript inventory;
    public int slot;

    void Start()
    {
        inventory = FindFirstObjectByType<InventoryScript>();
    }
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

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Clicked Slot");
        inventory.RemoveOne(slot);

    }

}
