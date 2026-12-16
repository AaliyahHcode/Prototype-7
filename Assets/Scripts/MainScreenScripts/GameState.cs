using UnityEngine;
using System.Collections.Generic;

public static class GameState 
{
    public static List<ItemData> inBag = new List<ItemData>(); //initialise teh list first to me accesed scross the other scripts and scenes

    //have counts for checklist
    public static int snakeSkins;
    public static int boarTusks;
    public static int fruit;
    public static int coins;
    public static int wood;
    public static int villagersHelped;

    //place player here after fight
    public static bool returning = false;
    public static Vector3 playerPosition;

    //who's the villager thats waiting for help and where
    public static Vector3 villagerPosition;
    public static ItemData villagerItem;

    // Boar or Snek and how many times they moved
    public static string enemy;
    public static int boarmoves;
    public static int snekmoves;
    
    //when collected add to list to finish game
    public static void Collect(ItemData item)
    {
        if (item.itemName == "Snake Skin") snakeSkins++;
        if (item.itemName == "Boar Tusk") boarTusks++;
        if (item.itemName == "Fruit") fruit++;
        if (item.itemName == "Coin") coins++;
        if (item.itemName == "Wood") wood++;

    }

    public static void HelpVillager()
    {
        villagersHelped++;
    }
    public static bool HasWon()
    {
        return villagersHelped >= 5;
    }
}
