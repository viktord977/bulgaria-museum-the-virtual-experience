using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SceneLoaderUI : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject loadingPanel;

    [Header("Loading UI")]
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private string baseText = "Loading";
    [SerializeField] private float dotInterval = 0.35f;

    [Header("Scenes")]
    [SerializeField] private string scene1Name = "MuseumRoom_A";
    [SerializeField] private string scene2Name = "MuseumRoom_B";
    [SerializeField] private string scene3Name = "MuseumRoom_C";

    private Coroutine dotsRoutine;
    private bool isLoading = false;

    private void Awake()
    {
        if (loadingText) loadingText.text = UiLocalizer.Translate(baseText);
        if (loadingPanel) loadingPanel.SetActive(false);
    }

    // BUTTON → Scene 1
    public void PlayScene1()
    {
        StartCoroutine(LoadSceneWithDots(scene1Name));
    }

    // BUTTON → Scene 2
    public void PlayScene2()
    {
        StartCoroutine(LoadSceneWithDots(scene2Name));
    }

    // BUTTON → Scene 3
    public void PlayScene3()
    {
        StartCoroutine(LoadSceneWithDots(scene3Name));
    }

    private IEnumerator LoadSceneWithDots(string sceneName)
    {
        // Ignore repeated clicks while a scene is already loading.
        if (isLoading) yield break;

        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError($"SceneLoaderUI: scene '{sceneName}' is not in the Build Profile scene list.", this);
            yield break;
        }

        isLoading = true;

        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (loadingPanel) loadingPanel.SetActive(true);

        if (dotsRoutine != null) StopCoroutine(dotsRoutine);
        dotsRoutine = StartCoroutine(AnimateDots());

        AsyncOperation op = SceneManager.LoadSceneAsync(sceneName);
        op.allowSceneActivation = true;

        while (!op.isDone)
            yield return null;
    }

    private IEnumerator AnimateDots()
    {
        int dots = 0;

        while (true)
        {
            dots = (dots + 1) % 4;

            if (loadingText)
                loadingText.text = UiLocalizer.Translate(baseText) + new string('.', dots);

            yield return new WaitForSeconds(dotInterval);
        }
    }
}