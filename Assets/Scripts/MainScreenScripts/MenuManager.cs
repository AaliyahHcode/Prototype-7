using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject menuButton; 
    public GameObject resumeButton;
    public GameObject Portlandbutton;
    public GameObject Boarterritorybutton;
    public GameObject Snekterritorybutton;
    public GameObject volumeslider;

    public Transform homestart;
    public Transform boarstart;
    public Transform snekstart;
    public PlayerScript player;

    void Start()
    {
        CloseMenu();
    }

    public void GoHome()
    {
        Debug.Log("homebutton clicked");
        player.transform.position = homestart.position;
        CloseMenu();
    }

    public void GoSnekTerritory()
    {
        Debug.Log("snekbutton clicked");
        player.transform.position = snekstart.position;
        CloseMenu();
    }

    public void GoBoarTerritory()
    {
        Debug.Log("boarbutton clicked");
        player.transform.position = boarstart.position;
        CloseMenu();
    }

    public void OpenMenu()
    {
        ShowButtons(true);
        menuButton.SetActive(false);
    }
    public void CloseMenu()
    {
        ShowButtons(false);
        menuButton.SetActive(true);
        volumeslider.SetActive(false);
    }

    void ShowButtons(bool show)
    {
        resumeButton.SetActive(show);
        Portlandbutton.SetActive(show);
        Boarterritorybutton.SetActive(show);
        Snekterritorybutton.SetActive(show);
        volumeslider.SetActive(show);
    }

    
}
