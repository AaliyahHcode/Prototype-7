using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    //What do I want the enemy to do?
    // Look for the player and run towards them (only left and right movement)
    // Have a stunned effect when hit by object (when resource or player hit)
    // Link hits to health
    // Jolt when it hits the player 
    private SpriteRenderer enemysprite;
    private Rigidbody2D rb;

    private PlayerMoveFightScene player;
    public FightManager fightManager;
    public CharacterHealthbar enemyhealthbar;

    public int health = 5;
    public float speed = 2f;
    private float stunTime = 0;
    private int maxHealth;


    void Start()
    {
        player = FindFirstObjectByType<PlayerMoveFightScene>();
        enemysprite = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        maxHealth = health;
        enemyhealthbar.SetHealth(health,maxHealth);

    }



    void Update()
    {
        if (stunTime > 0)
        {
            stunTime -= Time.deltaTime;
            return;
        }
        float direction = 1;

        if (player.transform.position.x < transform.position.x)
        {
            direction = -1;
        }

        enemysprite.flipX = direction < 0;
        rb.linearVelocity = new Vector2(direction * speed, rb.linearVelocity.y);
    }

    public void TakeHit(int damage)
    {
        health -= damage;

        enemyhealthbar.SetHealth(health, maxHealth);

        stunTime = 0.5f;

        if (health <= 0)
        {
            fightManager.Win();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            float direction = 1;

            if (player.transform.position.x < transform.position.x)
            {
                direction = -1;
            }
            player.TakeHit(direction);
            stunTime = 0.5f;
        }
    }
}
