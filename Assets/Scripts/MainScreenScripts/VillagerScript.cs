using UnityEngine;
using TMPro;
using System.ComponentModel;
using JetBrains.Annotations;

public class VillagerScript : MonoBehaviour
{
    // Villager is highlighted in the scene using light2d so teh player knows where to go to help someone
    //villager should hover close to the houses with "house" tag and destroy after the player gives them the item they wanted
    // when the player collides with the villager (both have tags) the villager says what item they want (treasure [coins], tree [wood or fruit], well [water])
    // if its treasure or tree then the player keeps their pickaxe, if its the well then the pickaxe tool changes to a bucket sprite that should be a child under the player

    public ItemData wantedItem; //current request
    private TextMeshProUGUI requestText; //For UI
    private bool playerNearby;
    public ItemData[] possibleRequests; // possible request
    private InventoryScript playerInventory;
    private PlayerScript player;
    private VillagerManager villagerManager;
    

    void Start()
    {
        villagerManager = FindAnyObjectByType<VillagerManager>();
        requestText = GameObject.Find("RequestText").GetComponent<TextMeshProUGUI>();
        wantedItem = possibleRequests[Random.Range(0, possibleRequests.Length)]; //pick random item to request
        
        requestText.text = "Need: " + wantedItem.itemName;
    }

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.D)) //deliver
        {
            GiveItem();
        } 
    }

    void GiveItem()
    {
        if (playerInventory.items.Contains(wantedItem))
        {
            Debug.Log("Villager helped");
            playerInventory.items.Remove(wantedItem);
            GameState.HelpVillager(); //increase helped count
            player.EquipPickaxe();
            //if game not won spawn another villager
            if (!GameState.HasWon())
            {
                villagerManager.SpawnVillager();
            }

            Destroy(gameObject);
        }
        else
        {
            Debug.Log("You dont have " + wantedItem.itemName );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
            player = other.GetComponent<PlayerScript>();
            playerInventory = other.GetComponent<InventoryScript>();
            if (wantedItem.itemName == "Water")
            {
                player.EquipBucket();
            }
            else 
            {
                player.EquipPickaxe();
            }

            requestText.text = "Excuse me Chief, please help. I need " + wantedItem.itemName + ". Press G to grab item and D to deliver/give the item.";
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            requestText.text = "Need: " + wantedItem.itemName;
        }
    }
}

