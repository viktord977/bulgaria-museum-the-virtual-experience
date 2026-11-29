using UnityEngine;

public class Back : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject settings;

    public void ShowMainMenu()
    {
        if (mainMenu) mainMenu.SetActive(true);
        if (settings) settings.SetActive(false);
    }

    public void ShowSettings()
    {
        if (mainMenu) mainMenu.SetActive(false);
        if (settings) settings.SetActive(true);
    }
}

