using UnityEngine;

public class RoomButtonSwitcher : MonoBehaviour
{
    [Header("Room Buttons (order matters)")]
    [SerializeField] private GameObject[] roomButtons;

    private int index = 0;

    private void Start()
    {
        UpdateButtons();
    }

    public void NextRoom()
    {
        if (roomButtons.Length == 0) return;

        index = (index + 1) % roomButtons.Length;
        UpdateButtons();
    }

    public void PreviousRoom()
    {
        if (roomButtons.Length == 0) return;

        index = (index - 1 + roomButtons.Length) % roomButtons.Length;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        for (int i = 0; i < roomButtons.Length; i++)
        {
            if (roomButtons[i] != null)
                roomButtons[i].SetActive(i == index);
        }
    }

    // Optional helper
    public int GetCurrentIndex()
    {
        return index;
    }
}
