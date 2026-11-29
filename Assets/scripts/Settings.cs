using UnityEngine;

public class Settings : MonoBehaviour
{
    public GameObject mainMenu;
    public GameObject settingsMenu;

    public void ShowMainMenu()
    {
        mainMenu.SetActive(true);
        settingsMenu.SetActive(false);
    }

    public void ShowSettings()
    {
        mainMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }
}
