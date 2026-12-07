using UnityEngine;
using TMPro;


[CreateAssetMenu(fileName = "Item", menuName = "NewItem")]
public class ItemData : ScriptableObject
{
    public Sprite icon;
    public string itemName;
    public int value;
}
