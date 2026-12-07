using TMPro;
using UnityEngine;

public class GatherScriptforPlayer : MonoBehaviour
{
    // when the player hits g, near the tree tag (get fruit or wood) or treasure chest (get coin)  or well (get water)note then grab the item and press D to drop the item off to the hightlighted villager.
    private InventoryScript inventory;
    private PlayerScript player;
    private ResourceRequest nearbyresource;

    void Start()
    {
        player = GetComponent<PlayerScript>();
        inventory = GetComponent<InventoryScript>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G)) //grab
        {
           if (nearbyresource != null)
            {
                nearbyresource.Gather(inventory, player);
            }
        }
    }

    

    private void OnTriggerEnter2D(Collider2D other) //set near object to the closest tagged obg
    {
        ResourceRequest resource = other.GetComponent<ResourceRequest>();
        if (resource != null)
        {
            nearbyresource = resource;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if(other.GetComponent<ResourceRequest>() == nearbyresource)
        {
            nearbyresource = null;
        }
    }
}
