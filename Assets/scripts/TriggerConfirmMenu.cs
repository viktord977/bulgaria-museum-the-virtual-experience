using UnityEngine;
using UnityEngine.SceneManagement;

public class TriggerConfirmMenu : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject confirmPanel;

    [Header("Who can trigger (tag)")]
    [SerializeField] private string playerTag = "Player";

    [Header("Scene")]
    [SerializeField] private string hubSceneName = "Hub";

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

        Open();
    }

    public void Open()
    {
        isOpen = true;

        if (confirmPanel)
            confirmPanel.SetActive(true);
    }

    // ✅ YES = go to Hub scene
    public void OnYes()
    {
        if (confirmPanel)
            confirmPanel.SetActive(false);

        isOpen = false;

        SceneManager.LoadScene(hubSceneName);
    }

    // ❌ NO = just close
    public void OnNo()
    {
        if (confirmPanel)
            confirmPanel.SetActive(false);

        isOpen = false;
    }
}