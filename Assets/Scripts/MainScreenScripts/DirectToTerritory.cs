using UnityEngine;
using UnityEngine.SceneManagement;

public class DirectToTerritory : MonoBehaviour
{
    

    public PlayerScript player;
    public void Territory1()
    {
        StartFightinNewScene("Boar");
    }

    public void Territory2()
    {
        StartFightinNewScene("Snake");
    }

    public void Territory3()
    {
        StartFightinNewScene("Boar");
    }

    void StartFightinNewScene(string nameOfenemy)
    {
        GameState.enemy = nameOfenemy;
        GameState.playerPosition = player.lastTile;
        GameState.returning = true;
        SceneManager.LoadScene("FightScene");
    }
}
