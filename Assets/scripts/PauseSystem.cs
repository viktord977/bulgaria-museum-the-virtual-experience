using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Movement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Turning;

public class PauseSystem : MonoBehaviour
{
    public static PauseSystem Instance;

    [Header("Pause Menu")]
    [SerializeField] private GameObject pauseMenuCanvas;
    [SerializeField] private float distanceFromPlayer = 2f;
    [SerializeField] private float heightOffset = 0f;

    [Header("Loading Text")]
    [SerializeField] private TMP_Text loadingText;
    [SerializeField] private string hubSceneName = "Hub";

    [Header("Input")]
    [SerializeField] private InputActionReference pauseAction;

    [Header("UI Sounds")]
    [SerializeField] private AudioSource uiAudioSource;
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip clickSound;

    private Transform playerCamera;
    private Behaviour[] movementScripts;
    private readonly List<Behaviour> movementDisabledByPause = new List<Behaviour>();

    // Menu objects hidden while only the loading text is shown, restored afterwards.
    private readonly List<GameObject> hiddenForLoading = new List<GameObject>();
    private readonly List<GameObject> shownForLoading = new List<GameObject>();

    private bool isPaused = false;
    private bool isLoading = false;

    private Coroutine loadingDotsRoutine;

    private void Awake()
    {
        // Returning to Hub loads a second PauseSystem; keep the persistent one.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        if (Instance != this) return;

        SceneManager.sceneLoaded += OnSceneLoaded;

        if (pauseAction != null && pauseAction.action != null)
        {
            pauseAction.action.performed += OnPausePressed;
            pauseAction.action.Enable();
        }
        else
        {
            Debug.LogWarning("PauseSystem has no Pause Action assigned; only the Escape key will open the menu.", this);
        }
    }

    private void OnDisable()
    {
        // A duplicate being destroyed must not unhook or disable the shared input action.
        if (Instance != this) return;

        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (pauseAction != null && pauseAction.action != null)
            pauseAction.action.performed -= OnPausePressed;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        if (Instance != this) return;

        RefreshSceneReferences();

        if (pauseMenuCanvas != null)
            pauseMenuCanvas.SetActive(false);

        if (loadingText != null)
            loadingText.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (Instance != this) return;

        // The XR rig's InputActionManager disables the whole XRI action asset when its scene
        // unloads, which also switches off our pause action; turn it back on.
        if (pauseAction != null && pauseAction.action != null && !pauseAction.action.enabled)
            pauseAction.action.Enable();

        // Desk-testing fallback (Editor / Windows build with a keyboard).
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame && !isLoading)
            TogglePause();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshSceneReferences();

        RestoreMenuAfterLoading();

        if (pauseMenuCanvas != null)
            pauseMenuCanvas.SetActive(false);

        isPaused = false;
        isLoading = false;

        // The old scene's locomotion providers are gone; the new scene's start in their own state.
        movementDisabledByPause.Clear();

        ExhibitionAudio.ResumeNarration();
    }

    private void RefreshSceneReferences()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera != null)
            playerCamera = mainCamera.transform;
        else
            Debug.LogWarning("PauseSystem could not find Main Camera.");

        if (pauseMenuCanvas != null && mainCamera != null)
        {
            Canvas canvas = pauseMenuCanvas.GetComponent<Canvas>();
            if (canvas != null)
                canvas.worldCamera = mainCamera;
        }

        movementScripts = new Behaviour[]
        {
            FindFirstObjectByType<ContinuousMoveProvider>(),
            FindFirstObjectByType<TeleportationProvider>(),
            FindFirstObjectByType<SnapTurnProvider>(),
            FindFirstObjectByType<ContinuousTurnProvider>()
        };
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (isLoading) return;

        TogglePause();
    }

    public void TogglePause()
    {
        if (isPaused)
            ClosePauseMenu();
        else
            OpenPauseMenu();
    }

    public void OpenPauseMenu()
    {
        if (isLoading) return;

        if (playerCamera == null)
            RefreshSceneReferences();

        if (playerCamera == null || pauseMenuCanvas == null)
        {
            Debug.LogWarning("PauseSystem cannot open: missing Main Camera or Pause Menu Canvas.", this);
            return;
        }

        isPaused = true;

        PlaceObjectInFrontOfPlayer(pauseMenuCanvas);

        pauseMenuCanvas.SetActive(true);

        SetMovementEnabled(false);

        ExhibitionAudio.PauseNarration();

        Debug.Log("PauseSystem: pause menu opened.", this);
    }

    public void ClosePauseMenu()
    {
        if (isLoading) return;

        isPaused = false;

        if (pauseMenuCanvas != null)
            pauseMenuCanvas.SetActive(false);

        SetMovementEnabled(true);

        ExhibitionAudio.ResumeNarration();
    }

    public void BackToHub()
    {
        if (isLoading) return;

        PlayClickSound();
        StartCoroutine(LoadHubRoutine());
    }

    private IEnumerator LoadHubRoutine()
    {
        isLoading = true;
        isPaused = false;

        SetMovementEnabled(false);

        if (loadingText != null && pauseMenuCanvas != null)
        {
            ShowOnlyLoadingText();

            if (loadingDotsRoutine != null)
                StopCoroutine(loadingDotsRoutine);

            loadingDotsRoutine = StartCoroutine(LoadingDotsRoutine());
        }
        else if (pauseMenuCanvas != null)
        {
            pauseMenuCanvas.SetActive(false);
        }

        AsyncOperation operation = SceneManager.LoadSceneAsync(hubSceneName);

        if (operation == null)
        {
            Debug.LogError($"PauseSystem could not load scene '{hubSceneName}'. Is it in the Build Profile scene list?", this);
            RestoreMenuAfterLoading();
            isLoading = false;
            isPaused = true;
            yield break;
        }

        while (!operation.isDone)
        {
            yield return null;
        }

        if (loadingDotsRoutine != null)
        {
            StopCoroutine(loadingDotsRoutine);
            loadingDotsRoutine = null;
        }

        isLoading = false;
    }

    // The loading text lives inside the (normally hidden) LoadingPannel of the pause menu,
    // so show that branch and hide everything else in the menu while the scene loads.
    private void ShowOnlyLoadingText()
    {
        hiddenForLoading.Clear();
        shownForLoading.Clear();

        Transform root = pauseMenuCanvas.transform;
        Transform node = loadingText.transform;

        while (node != null && node != root)
        {
            if (!node.gameObject.activeSelf)
            {
                node.gameObject.SetActive(true);
                shownForLoading.Add(node.gameObject);
            }

            Transform parent = node.parent;
            if (parent == null) break;

            foreach (Transform sibling in parent)
            {
                if (sibling != node && sibling.gameObject.activeSelf)
                {
                    sibling.gameObject.SetActive(false);
                    hiddenForLoading.Add(sibling.gameObject);
                }
            }

            node = parent;
        }

        pauseMenuCanvas.SetActive(true);
    }

    private void RestoreMenuAfterLoading()
    {
        foreach (GameObject obj in hiddenForLoading)
        {
            if (obj != null)
                obj.SetActive(true);
        }

        foreach (GameObject obj in shownForLoading)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        hiddenForLoading.Clear();
        shownForLoading.Clear();
    }

    private IEnumerator LoadingDotsRoutine()
    {
        while (true)
        {
            loadingText.text = UiLocalizer.Translate("Loading.");
            yield return new WaitForSecondsRealtime(0.35f);

            loadingText.text = UiLocalizer.Translate("Loading..");
            yield return new WaitForSecondsRealtime(0.35f);

            loadingText.text = UiLocalizer.Translate("Loading...");
            yield return new WaitForSecondsRealtime(0.35f);
        }
    }

    public void PlayHoverSound()
    {
        if (uiAudioSource != null && hoverSound != null)
        {
            uiAudioSource.PlayOneShot(hoverSound);
        }
    }

    public void PlayClickSound()
    {
        if (uiAudioSource != null && clickSound != null)
        {
            uiAudioSource.PlayOneShot(clickSound);
        }
    }

    private void PlaceObjectInFrontOfPlayer(GameObject obj)
    {
        if (obj == null || playerCamera == null)
            return;

        Vector3 forward = playerCamera.forward;

        forward.y = 0f;

        // Looking straight up/down: use the head's up vector to find "forward".
        if (forward.sqrMagnitude < 0.001f)
        {
            forward = playerCamera.up;
            forward.y = 0f;
        }

        forward.Normalize();

        Vector3 targetPosition =
            playerCamera.position +
            forward * distanceFromPlayer;

        targetPosition.y =
            playerCamera.position.y + heightOffset;

        obj.transform.position = targetPosition;

        obj.transform.rotation =
            Quaternion.LookRotation(forward);
    }

    // Pausing remembers which providers it switched off, so resuming does not turn on
    // providers the rig keeps disabled on purpose (e.g. continuous turn when snap turn is used).
    private void SetMovementEnabled(bool enabled)
    {
        if (!enabled)
        {
            if (movementScripts == null)
                return;

            foreach (Behaviour script in movementScripts)
            {
                if (script != null && script.enabled && !movementDisabledByPause.Contains(script))
                {
                    script.enabled = false;
                    movementDisabledByPause.Add(script);
                }
            }
        }
        else
        {
            foreach (Behaviour script in movementDisabledByPause)
            {
                if (script != null)
                    script.enabled = true;
            }

            movementDisabledByPause.Clear();
        }
    }
}
