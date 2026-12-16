using UnityEngine;
using TMPro;

public class PlayerMoveFightScene : MonoBehaviour
{
    //What do I want the player to be able to do in this scene?
    // Move left, right and jump over the boar
    // A to attack - it throws projectile at Boar
    // Use Inventory (1,2,3 etc) for object to throw at choice or use pickaxe to hit
    // When hit (collides) with the boar, stumble backwards [use tags]
    // Health is linked with healthbar
    public static PlayerMoveFightScene Instance;
    private SpriteRenderer playerSprite;
    public int playerhealth = 10;
    public CharacterHealthbar playerhealthbar;
    public float playerSpeed = 3.0f;
    public float playerJumpVelocity = 7f;

    public FightManager fightManager;
    public EnemyMovement boar;
    public EnemyMovement snek;

    public ItemData pickaxe;
    public Sprite stoneSprite; //added so that when the player has no inventory they can use the empty slots to throw sones at teh enemy anyway

    public GameObject thrownItemprefab;
    public AudioSource audioSource;
    public AudioClip throwSound;

    private Rigidbody2D rb;
    private int maxhealth;
    private float facing = 1; // -1 is left
    private float stunTime = 0;

    private bool onGround = false;


    void Start()
    {
        Instance = this;
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();  
        maxhealth = playerhealth;
        playerhealthbar.SetHealth(playerhealth, maxhealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (stunTime > 0)
        {
            stunTime -= Time.deltaTime;
            return;
        }
        MovePlayer();
    }

    public void MovePlayer()
    {
        float direction = 0;
        if (Input.GetKey(KeyCode.LeftArrow))
            direction = -1;

        if (Input.GetKey(KeyCode.RightArrow))
            direction = 1;

        if (direction != 0)
            facing = direction;

        if (direction < 0)
        {
            playerSprite.flipX = true;
        }
        else if (direction > 0)
        {
            playerSprite.flipX = false;
        }

        rb.linearVelocity = new Vector2(direction * playerSpeed, rb.linearVelocity.y);

        if (Input.GetKeyDown(KeyCode.Space) && onGround)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, playerJumpVelocity);
            onGround = false;
        }
    }
    public void ThrowFromSlot(int slotIndex)
    {
        Vector3 start = transform.position + new Vector3(facing * 0.8f, 0, 0);
        GameObject thrown = Instantiate(thrownItemprefab, start, Quaternion.identity);
        thrown.GetComponent<ThrownItem>().direction = facing;
        
        if (audioSource != null && throwSound != null)
        {
            audioSource.PlayOneShot(throwSound);
        }

        //for teh empty slot throwing teh stone
        if(slotIndex >= GameState.inBag.Count)
        {
            thrown.GetComponent<SpriteRenderer>().sprite = stoneSprite;
            return;
        }

        ItemData item = GameState.inBag[slotIndex];
        //pickaxe attack
        if (item == pickaxe)
        {
            Destroy(thrown);
            EnemyMovement enemy = GameState.enemy == "Boar" ? boar : snek;

            if (Vector2.Distance(transform.position, enemy.transform.position) < 1.5f)
            {
                enemy.TakeHit(2);
            }
            return;
        }
        //throw inv item
        thrown.GetComponent <SpriteRenderer>().sprite = item.icon;
        GameState.inBag.RemoveAt(slotIndex);
    }
    public void TakeHit(float pushDirection)
    {
        playerhealth--;
        playerhealthbar.SetHealth(playerhealth, maxhealth);
        stunTime = 0.3f;
        rb.linearVelocity = new Vector2(pushDirection * 4f, 2.5f);

        if (playerhealth <= 0)
        {
            fightManager.Lose();
        }

    }

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = true;
            Debug.Log("on ground");
        }

    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            onGround = false;
            Debug.Log("not on ground");
        }
    }

    private void OnDestroy()  //clear the onpoint reference for the fight scene
    {
        if(Instance == this)
        {
            Instance = null;
        }
    }
}
