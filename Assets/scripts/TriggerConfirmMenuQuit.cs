using UnityEngine;

public class TriggerQuitConfirmQuit : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject confirmPanel;

    [Header("Who can trigger (tag)")]
    [SerializeField] private string playerTag = "Player";

    private bool isOpen = false;

    private void Awake()
    {
        if (confirmPanel)
            confirmPanel.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isOpen) return;
        if (!other.CompareTag(playerTag)) return;

        OpenPanel();
    }

    public void OpenPanel()
    {
        isOpen = true;

        if (confirmPanel)
            confirmPanel.SetActive(true);
    }

    // ✅ YES = quit application
    public void ConfirmQuit()
    {
        if (confirmPanel)
            confirmPanel.SetActive(false);

        isOpen = false;

        QuitApplication();
    }

    // ❌ NO = just close
    public void CancelQuit()
    {
        if (confirmPanel)
            confirmPanel.SetActive(false);

        isOpen = false;
    }

    private void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}