using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    //code from unity documentation and unity discussioon posts
    public Slider volumeslider;

    void Start()
    {
        float savedVolume = PlayerPrefs.GetFloat("Volume", 1f);
        volumeslider.value = savedVolume;
        AudioListener.volume = savedVolume;
        volumeslider.onValueChanged.AddListener(ChangeVolume);
    }

    public void ChangeVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
        PlayerPrefs.Save();
    }
}
