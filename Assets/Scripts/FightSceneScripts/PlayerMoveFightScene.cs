using UnityEngine;

public class PlayerMoveFightScene : MonoBehaviour
{
    //What do I want the player to be able to do in this scene?
    // Move left, right and jump over the boar
    // A to attack - it throws projectile at Boar
    // Use Inventory (1,2,3 etc) for object to throw at choice or use pickaxe to hit
    // When hit (collides) with the boar, stumble backwards [use tags]
    // Health is linked with healthbar

    public int playerhealth = 10;
    public GameObject PlayerHealthBar;
    public float playerSpeed = 1.0f;
    public float playerJumpVelocity = 2.5f;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PlayerHealth();
    }

    public void PlayerHealth()
    {
        Debug.Log("hi");
    }
}
