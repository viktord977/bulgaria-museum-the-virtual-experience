using UnityEngine;

public class BackQuit : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject AreYouSure;

    public void BackMainMenu()
    {
        if (mainMenu) mainMenu.SetActive(true);
        if (AreYouSure) AreYouSure.SetActive(false);
    }

    public void ShowAreYouSure()
    {
        if (mainMenu) mainMenu.SetActive(false);
        if (AreYouSure) AreYouSure.SetActive(true);
    }
}

