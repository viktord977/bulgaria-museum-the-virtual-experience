using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// A small world-space health bar that follows its NPC and turns to face the
/// camera (billboard). Works with either a UI Slider or a filled UI Image.
///
/// SETUP (recommended prefab):
///   1. Create an empty child on the NPC, e.g. "HealthBar", positioned above the head.
///   2. Add a Canvas (Render Mode = World Space), shrink its scale to ~0.005.
///   3. Add a background Image and a foreground Image (Image Type = Filled,
///      Fill Method = Horizontal) OR a UI Slider (Min 0, Max 1).
///   4. Put this component on the "HealthBar" object and drag the Slider or the
///      filled Image into the matching field.
///   5. Drag this NPCHealthBar into the NPC's NPCHealth -> Health Bar field.
///
/// In VR the "camera" is the player's head (Camera.main), so the bar always
/// faces the player.
/// </summary>
[DisallowMultipleComponent]
public class NPCHealthBar : MonoBehaviour
{
    [Header("Fill (use one of these)")]
    [Tooltip("Optional UI Slider (value range 0..1).")]
    [SerializeField] private Slider slider;
    [Tooltip("Optional UI Image set to Filled / Horizontal (uses fillAmount 0..1).")]
    [SerializeField] private Image fillImage;
    [Tooltip("Optional colour tint over health (left = 0 HP, right = full). Applied to the fill Image only.")]
    [SerializeField] private Gradient colorOverHealth;

    [Header("Billboard")]
    [SerializeField] private bool faceCamera = true;
    [Tooltip("Keep the bar upright (ignore camera pitch). Usually nicer in VR.")]
    [SerializeField] private bool lockYAxis = true;

    [Header("Visibility (optional)")]
    [Tooltip("If set, Show/Hide fade this instead of toggling the GameObject.")]
    [SerializeField] private CanvasGroup canvasGroup;

    private Transform cam;

    private void Awake()
    {
        CacheCamera();

        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = 1f;
        }
    }

    private void LateUpdate()
    {
        if (!faceCamera) return;

        if (cam == null) CacheCamera();
        if (cam == null) return;

        Vector3 dir = transform.position - cam.position;
        if (lockYAxis) dir.y = 0f;
        if (dir.sqrMagnitude < 0.0001f) return;

        transform.rotation = Quaternion.LookRotation(dir);
    }

    /// <summary>Set the displayed health as a normalized value (0 = empty, 1 = full).</summary>
    public void SetHealth01(float t)
    {
        t = Mathf.Clamp01(t);

        if (slider != null)
            slider.value = t;

        if (fillImage != null)
        {
            fillImage.fillAmount = t;
            if (colorOverHealth != null)
                fillImage.color = colorOverHealth.Evaluate(t);
        }
    }

    public void Show()
    {
        if (canvasGroup != null) canvasGroup.alpha = 1f;
        else if (!gameObject.activeSelf) gameObject.SetActive(true);
    }

    public void Hide()
    {
        if (canvasGroup != null) canvasGroup.alpha = 0f;
        else if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    private void CacheCamera()
    {
        Camera main = Camera.main;
        if (main != null) cam = main.transform;
    }
}
