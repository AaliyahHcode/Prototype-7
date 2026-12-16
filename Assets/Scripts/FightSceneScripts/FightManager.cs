using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class FightManager : MonoBehaviour
{
    public GameObject boar;
    public GameObject snek;
    public ItemData boartusk;
    public ItemData snakeskin;
    void Start()
    {
        Debug.Log("Enemy = " + GameState.enemy);
        boar.SetActive(GameState.enemy == "Boar");
        snek.SetActive(GameState.enemy == "Snek");
    }

    
    void Update()
    {
        
    }

    public void Win()
    {
        if (GameState.enemy == "Boar")
        {
            GiveResource(boartusk);
        }
        else
        {
            GiveResource(snakeskin);
        }
        Leave();
    }

    public void Lose()
    {
        Leave();
    }

    void GiveResource(ItemData item)
    {
        if(GameState.inBag != null && GameState.inBag.Count < 6)
        {
            GameState.inBag.Add(item);
        }
    }
    void Leave()
    {
        if (GameState.enemy == "Boar") //move teh boar so teh player doesnt go straight back into fight
        {
            GameState.boarmoves++;
        }
        else
        {
            GameState.snekmoves++;
        }
        SceneManager.LoadScene("MainGameScreen");
    }
    
}
