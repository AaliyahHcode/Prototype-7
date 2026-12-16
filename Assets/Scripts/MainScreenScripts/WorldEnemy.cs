using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WorldEnemy : MonoBehaviour
{
    public string enemyName; //is it a boar or snek
    public Transform[] spots; //where enemy can move to
    public PlayerScript player;
    void Start()
    {
        int moves = GameState.boarmoves;
        if (enemyName == "Snek")
        {
            moves = GameState.snekmoves;
        }
        if (moves > 0)
        {
            //go back first spot after last spot
            transform.position = spots[moves % spots.Length].position;
        }
    }

    

    //start fight when player near
    void Update()
    {
        if (Vector2.Distance(transform.position, player.transform.position) < 0.5f)
        {
            GameState.enemy = enemyName;
            GameState.playerPosition = player.lastTile;
            GameState.returning = true;
            SceneManager.LoadScene("FightScene");
        }
    }
}
