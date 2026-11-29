using UnityEngine;
using UnityEngine.InputSystem;

public class SettingsMenuToggle : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private Transform settingsCanvas;

    [Header("Input")]
    [SerializeField] private InputActionReference menuButton;

    [Header("Camera")]
    [SerializeField] private Transform playerCamera;
    [SerializeField] private float distanceFromCamera = 1.2f;
    [SerializeField] private float verticalOffset = -0.1f;

    [Header("Movement To Disable")]
    [SerializeField] private MonoBehaviour[] movementScriptsToDisable;

    private bool isOpen = false;
    private bool warnedNoPanel = false;

    private void Awake()
    {
        ResolveReferences();

        if (settingsPanel != null)
            settingsPanel.SetActive(false);
        else
            WarnNoPanel();
    }

    /// <summary>
    /// Fill in references that are safe to auto-resolve, so the menu still works
    /// when the Inspector wiring is incomplete:
    ///   - playerCamera  -> Camera.main (the VR head) if unassigned
    ///   - settingsCanvas <-> settingsPanel are derived from each other if only one is set
    /// NOTE: settingsPanel itself cannot be auto-found reliably; it must be assigned
    /// in the Inspector. A clear warning is logged when it is missing.
    /// </summary>
    private void ResolveReferences()
    {
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;

        if (settingsCanvas == null && settingsPanel != null)
            settingsCanvas = settingsPanel.transform;

        if (settingsPanel == null && settingsCanvas != null)
            settingsPanel = settingsCanvas.gameObject;
    }

    private void WarnNoPanel()
    {
        if (warnedNoPanel) return;
        warnedNoPanel = true;
        Debug.LogWarning(
            $"{name}: SettingsMenuToggle has no 'Settings Panel' assigned, so the in-game " +
            "settings menu cannot open. Assign the settings panel GameObject (and optionally " +
            "the Settings Canvas) in the Inspector.", this);
    }

    private void OnEnable()
    {
        if (menuButton != null)
            menuButton.action.performed += OnMenuPressed;
    }

    private void OnDisable()
    {
        if (menuButton != null)
            menuButton.action.performed -= OnMenuPressed;
    }

    private void OnMenuPressed(InputAction.CallbackContext context)
    {
        // The menu button belongs to PauseSystem when it exists; don't open a second menu on top of it.
        if (PauseSystem.Instance != null) return;

        ToggleMenu();
    }

    public void ToggleMenu()
    {
        isOpen = !isOpen;

        if (isOpen)
            OpenMenu();
        else
            CloseMenu();
    }

    private void OpenMenu()
    {
        // Camera may only exist after the XR rig spawns, so try again here.
        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;

        if (settingsPanel == null)
        {
            // Nothing to show: warn, and do not lock the player's movement.
            WarnNoPanel();
            isOpen = false;
            return;
        }

        if (settingsCanvas != null && playerCamera != null)
            PositionCanvasInFrontOfPlayer();

        settingsPanel.SetActive(true);

        SetMovementEnabled(false);
    }

    private void CloseMenu()
    {
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        SetMovementEnabled(true);
    }

    private void PositionCanvasInFrontOfPlayer()
    {
        Vector3 forward = playerCamera.forward;
        forward.y = 0f;
        forward.Normalize();

        if (forward.sqrMagnitude < 0.001f)
            forward = playerCamera.forward;

        Vector3 targetPosition =
            playerCamera.position +
            forward * distanceFromCamera +
            Vector3.up * verticalOffset;

        settingsCanvas.position = targetPosition;

        Vector3 lookDirection = settingsCanvas.position - playerCamera.position;
        lookDirection.y = 0f;

        if (lookDirection.sqrMagnitude > 0.001f)
        {
            settingsCanvas.rotation = Quaternion.LookRotation(lookDirection);
        }
    }

    private void SetMovementEnabled(bool enabled)
    {
        if (movementScriptsToDisable == null) return;

        foreach (MonoBehaviour script in movementScriptsToDisable)
        {
            if (script != null)
                script.enabled = enabled;
        }
    }
}