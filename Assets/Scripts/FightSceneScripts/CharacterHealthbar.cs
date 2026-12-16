using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class CharacterHealthbar : MonoBehaviour
{
    public Slider slider;
    public void SetHealth(int health, int maxhealth)
    {
        slider.maxValue = maxhealth;
        slider.value = health;
    }
}
