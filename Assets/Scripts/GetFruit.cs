using TMPro;
using UnityEngine;

public class GetFruit : MonoBehaviour
{
    // when the player hits g, near the tree tag (get fruit or wood) or treasure chest (get coin)  or well (get water)note then grab the item and press D to drop the item off to the hightlighted villager.
    private GameObject nearObj;
    private PlayerScript player;
    public TextMeshProUGUI itemEquippedWith;

    void Start()
    {
        player = GetComponent<PlayerScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) //grab
        {
            GatherItem();
        }
        if (Input.GetKeyDown(KeyCode.T)) //toss
        {
            TossItem();
        }
    }

    void GatherItem()
    {
        // check if already carrying smthn
        if (player.inventory.Count >= player.maxInventorySize)
        {
            Debug.Log("Inventory Full");
            return;
        }

        if (nearObj == null)
            return;

        if (nearObj.CompareTag("Tree"))
        {
            if(Random.Range(0,2) == 0)
            {
                player.inventory.Add(PlayerScript.ItemType.Fruit);
                Debug.Log("Got Fruit");
                UpdateInventoryUI();

            }
            else
            {
                player.inventory.Add(PlayerScript.ItemType.Wood);
                Debug.Log("Got Wood");
                UpdateInventoryUI();
            }
        }

        else if (nearObj.CompareTag("Treasure"))
        {
            player.inventory.Add(PlayerScript.ItemType.Coin);
            Debug.Log("Got Coin");
            UpdateInventoryUI();

        }

        else if (nearObj.CompareTag("Well"))
        {
            player.EquipBucket();
            player.inventory.Add(PlayerScript.ItemType.Water);
            Debug.Log("Got Water");
            UpdateInventoryUI();

        }
    }

    void TossItem()
    {
        if (player.inventory.Count == 0)
        {
            Debug.Log("Nothing to toss");
            return;
        }

        PlayerScript.ItemType itemToRemove =
            player.inventory[player.inventory.Count - 1];

        Debug.Log(itemToRemove + " Tossed");

        player.inventory.RemoveAt(player.inventory.Count - 1);

        UpdateInventoryUI();
    }

    void UpdateInventoryUI()
    {
        itemEquippedWith.text = "Inventory:";
        foreach (PlayerScript.ItemType item in player.inventory)
        {
            itemEquippedWith.text += item + "\n";
        }
    }

    private void OnTriggerEnter2D(Collider2D other) //set near object to the closest tagged obg
    {
        if (other.CompareTag("Tree") || other.CompareTag("Treasure") || other.CompareTag("Well"))
        {
            nearObj = other.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject == nearObj)
        {
            nearObj = null;
        }
    }
}
