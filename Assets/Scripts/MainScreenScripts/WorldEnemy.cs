using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldEnemy : MonoBehaviour
{
    public string enemyName; //is it a boar or snek
    public Transform[] spots; //where enemy can move to
    public PlayerScript player;

    //change distance encounter
    public float encounterDistance = 1.5f;
    private bool startingfight = false;
    void Start()
    {
        if (player  == null)
        {
            player = FindFirstObjectByType<PlayerScript>();
        }
        int moves = GameState.boarmoves;

        if (enemyName == "Snek")
        {
            moves = GameState.snekmoves;
        }
        if (moves > 0 && spots != null && spots.Length > 0)
        {
            //go back first spot after last spot
            transform.position = spots[moves % spots.Length].position;
        }
    }

    void Update()
    {
        if (startingfight || player == null)
            return;
        float distance = Vector2.Distance(transform.position, player.transform.position);
        if (distance < encounterDistance)
        {
            StartFight();
        }
    }

    //start fight when player near
    void StartFight()
    {
        startingfight = true;
        GameState.enemy = enemyName;
        GameState.playerPosition = player.lastTile;
        GameState.returning = true;
        Debug.Log("Starting a fight with" + enemyName);
        SceneManager.LoadScene("FightScene");
    }
}
