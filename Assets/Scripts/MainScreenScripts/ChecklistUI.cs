using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChecklistUI : MonoBehaviour
{
    public TextMeshProUGUI checklistText;

    // Update is called once per frame
    void Update()
    {
        UpdateChecklist();
    }

    void UpdateChecklist()
    {
        if (checklistText == null)
            return;
        checklistText.text = "Main Objective\n" + "Help Villagers: " + GameState.villagersHelped + "/5\n" + 
            "Fruit: " + GameState.fruit + "\n" +
            "Coins: " + GameState.coins + "\n" +
            "Wood: " + GameState.wood;
        if (GameState.HasWon())
        {
            checklistText.text += "\n\nYOU WIN!";
        }
    }
}
