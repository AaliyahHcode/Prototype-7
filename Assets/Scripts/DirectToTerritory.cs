using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DirectToTerritory : MonoBehaviour
{
    public GameObject territory1button;
    public GameObject territory2button;
    public GameObject territory3button;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Territory1()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void Territory2()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void Territory3()
    {
        SceneManager.LoadSceneAsync(2);
    }

    IEnumerator LoadYourAsyncScene() //from unity documentation
    {
        // The Application loads the Scene in the background as the current Scene runs.
        // This is particularly good for creating loading screens.
        // You could also load the Scene by using sceneBuildIndex. In this case Scene2 has
        // a sceneBuildIndex of 1 as shown in Build Settings.

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("Territory2");

        // Wait until the asynchronous scene fully loads
        while (!asyncLoad.isDone)
        {
            yield return null;
        }

        //change to when the button is pressed OR when of a certain grid space
    }
}
