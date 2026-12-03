using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.UI;

// Lift / hover / grab / return controller for a museum artifact (the Golden Vase).
// Resting  -> LiftUp() (button) -> Raising -> Hovering (kinematic, no gravity, grabbable)
// Hovering -> grabbed           -> Held
// Held     -> released          -> Returning -> Resting (locked until the button is pressed again)
// Any state -> ReturnToOriginalPosition() (player left the zone) -> Returning -> Resting
public class MuseumArtifactReturnOnly : MonoBehaviour
{
    [Header("Return Point")]
    [SerializeField] private Transform returnPoint;

    [Header("Rotation")]
    [SerializeField] private bool useStartRotation = true;
    [SerializeField] private Vector3 returnEulerRotation = new Vector3(0f, 0f, 0f);

    [Header("Return Settings")]
    [SerializeField] private float returnSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 3.5f;

    [Header("Lift Settings")]
    [SerializeField] private float liftHeight = 0.12f;
    [SerializeField] private float liftDuration = 1.2f;
    [Tooltip("If true, LiftUp only works after the exhibit zone allows it (SetGrabbable(true) from the glass box detector).")]
    [SerializeField] private bool requireZonePermission = true;

    [Header("Lift Button")]
    [Tooltip("Optional designed button. If empty, a small world-space Lift button is created above the stand.")]
    [SerializeField] private Button liftButton;
    [SerializeField] private bool createLiftButtonIfMissing = true;
    [SerializeField] private float liftButtonHeight = 0.55f;
    [SerializeField] private string liftButtonLabel = "Lift";

    [Header("Collider")]
    [Tooltip("Refit the BoxCollider to the mesh at startup so the grab volume always surrounds the vase.")]
    [SerializeField] private bool fitColliderToMesh = true;

    [Header("Debug")]
    [SerializeField] private bool logStateChanges = true;

    [Header("Components")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private Rigidbody rb;

    private enum ArtifactState
    {
        Resting,
        Raising,
        Hovering,
        Held,
        Returning
    }

    private ArtifactState state = ArtifactState.Resting;
    private Coroutine moveRoutine;
    private bool zoneAllowsInteraction = false;
    private bool isForcingRelease = false;
    private Quaternion savedReturnRotation;
    private GameObject liftButtonRoot;
    private bool ownsLiftButton = false;
    private Transform playerCamera;

    private void Awake()
    {
        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();

        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (fitColliderToMesh)
            FitBoxColliderToMesh();

        if (grabInteractable != null)
        {
            // Hold the vase where the hand touches it (no snap to the imported model's rotated pivot),
            // move it kinematically, and never throw it or turn gravity on when released.
            grabInteractable.useDynamicAttach = true;
            grabInteractable.movementType = XRBaseInteractable.MovementType.Instantaneous;
            grabInteractable.throwOnDetach = false;
            grabInteractable.forceGravityOnDetach = false;

            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnDropped);
        }
        else
        {
            Debug.LogWarning($"{name}: MuseumArtifactReturnOnly has no XRGrabInteractable.", this);
        }

        FreezePhysics();
    }

    private void Start()
    {
        savedReturnRotation = useStartRotation
            ? transform.rotation
            : Quaternion.Euler(returnEulerRotation);

        MoveInstantToReturnPoint();
        SetupLiftButton();
    }

    private void Update()
    {
        UpdateLiftButton();
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnDropped);
        }

        if (liftButton != null)
            liftButton.onClick.RemoveListener(LiftUp);

        if (ownsLiftButton && liftButtonRoot != null)
            Destroy(liftButtonRoot);
    }

    // BUTTON -> raise the vase off its stand so it can be grabbed.
    public void LiftUp()
    {
        if (state != ArtifactState.Resting) return;

        if (requireZonePermission && !zoneAllowsInteraction)
        {
            Debug.Log($"{name}: LiftUp ignored, the exhibit zone has not allowed interaction yet.", this);
            return;
        }

        if (returnPoint == null)
        {
            Debug.LogError("Return Point missing on " + gameObject.name);
            return;
        }

        SetState(ArtifactState.Raising);
        SetGrabEnabled(false);
        FreezePhysics();

        Vector3 raisedPosition = returnPoint.position + Vector3.up * liftHeight;
        StartMove(LiftRoutine(raisedPosition));
    }

    // Called by GlassBoxOpenCloseDetector: true while the case is open and the player is inside.
    public void SetGrabbable(bool value)
    {
        if (logStateChanges && value != zoneAllowsInteraction)
            Debug.Log($"{name}: exhibit zone {(value ? "allows" : "blocks")} interaction.", this);

        zoneAllowsInteraction = value;

        if (!value && state == ArtifactState.Hovering)
            SetGrabEnabled(false);
        else if (value && state == ArtifactState.Hovering)
            SetGrabEnabled(true);
    }

    // Called when the player leaves the exhibit zone: release if held and glide back to the stand.
    public void ReturnToOriginalPosition()
    {
        if (returnPoint == null)
        {
            Debug.LogError("Return Point missing on " + gameObject.name);
            return;
        }

        ForceReleaseIfHeld();

        if (state == ArtifactState.Resting || state == ArtifactState.Returning)
            return;

        BeginReturn();
    }

    public void MoveInstantToReturnPoint()
    {
        if (returnPoint == null)
        {
            Debug.LogError("Return Point missing on " + gameObject.name);
            return;
        }

        ForceReleaseIfHeld();
        StopMove();

        transform.position = returnPoint.position;
        transform.rotation = savedReturnRotation;

        SetState(ArtifactState.Resting);
        SetGrabEnabled(false);
        FreezePhysics();
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (state != ArtifactState.Hovering || (requireZonePermission && !zoneAllowsInteraction))
        {
            ForceReleaseIfHeld();
            return;
        }

        StopMove();
        SetState(ArtifactState.Held);
        FreezePhysics();
    }

    private void OnDropped(SelectExitEventArgs args)
    {
        // Releases we caused ourselves are handled by the caller, not here (prevents return loops).
        if (isForcingRelease) return;
        if (state != ArtifactState.Held) return;

        BeginReturn();
    }

    private void BeginReturn()
    {
        SetState(ArtifactState.Returning);
        SetGrabEnabled(false);
        FreezePhysics();
        StartMove(ReturnRoutine());
    }

    private IEnumerator LiftRoutine(Vector3 raisedPosition)
    {
        Vector3 startPosition = transform.position;
        Quaternion startRotation = transform.rotation;
        float elapsed = 0f;

        while (elapsed < liftDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / liftDuration);

            transform.position = Vector3.Lerp(startPosition, raisedPosition, t);
            transform.rotation = Quaternion.Slerp(startRotation, savedReturnRotation, t);
            yield return null;
        }

        transform.position = raisedPosition;
        transform.rotation = savedReturnRotation;
        moveRoutine = null;

        SetState(ArtifactState.Hovering);
        FreezePhysics();
        SetGrabEnabled(!requireZonePermission || zoneAllowsInteraction);
    }

    private IEnumerator ReturnRoutine()
    {
        while (Vector3.Distance(transform.position, returnPoint.position) > 0.005f ||
               Quaternion.Angle(transform.rotation, savedReturnRotation) > 0.5f)
        {
            transform.position = Vector3.Lerp(transform.position, returnPoint.position, Time.deltaTime * returnSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, savedReturnRotation, Time.deltaTime * rotationSpeed);
            yield return null;
        }

        transform.position = returnPoint.position;
        transform.rotation = savedReturnRotation;
        moveRoutine = null;

        SetState(ArtifactState.Resting);
        FreezePhysics();
        SetGrabEnabled(false);
    }

    private void StartMove(IEnumerator routine)
    {
        StopMove();
        moveRoutine = StartCoroutine(routine);
    }

    private void StopMove()
    {
        if (moveRoutine != null)
        {
            StopCoroutine(moveRoutine);
            moveRoutine = null;
        }
    }

    private void SetGrabEnabled(bool value)
    {
        if (grabInteractable == null) return;

        // Disabling while held makes XRI cancel the grab; guard so OnDropped does not start a second return.
        if (!value && grabInteractable.isSelected)
            ForceReleaseIfHeld();

        grabInteractable.enabled = value;
    }

    private void FreezePhysics()
    {
        if (rb == null) return;

        // Velocities can only be cleared on a non-kinematic body; doing it afterwards logs warnings.
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.isKinematic = true;
        rb.useGravity = false;
    }

    private void ForceReleaseIfHeld()
    {
        if (grabInteractable == null) return;
        if (!grabInteractable.isSelected) return;
        if (grabInteractable.interactionManager == null) return;

        var interactor = grabInteractable.firstInteractorSelecting;
        if (interactor == null) return;

        isForcingRelease = true;
        grabInteractable.interactionManager.SelectExit(interactor, grabInteractable);
        isForcingRelease = false;

        FreezePhysics();
    }

    private void SetState(ArtifactState newState)
    {
        if (logStateChanges && newState != state)
            Debug.Log($"{name}: vase {state} -> {newState}", this);

        state = newState;
    }

    // Same math as Tools > VR Museum > Fit Box Collider To Mesh, done at runtime so a stale
    // Inspector value can never leave the grab volume beside the mesh.
    private void FitBoxColliderToMesh()
    {
        BoxCollider box = GetComponent<BoxCollider>();
        if (box == null) return;

        Matrix4x4 worldToLocal = transform.worldToLocalMatrix;
        Bounds local = new Bounds();
        bool has = false;

        foreach (MeshFilter mf in GetComponentsInChildren<MeshFilter>())
        {
            if (mf.sharedMesh != null)
                EncapsulateMeshBounds(mf.sharedMesh.bounds, mf.transform, worldToLocal, ref local, ref has);
        }

        foreach (SkinnedMeshRenderer smr in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            if (smr.sharedMesh != null)
                EncapsulateMeshBounds(smr.sharedMesh.bounds, smr.transform, worldToLocal, ref local, ref has);
        }

        if (!has)
        {
            Debug.LogWarning($"{name}: no mesh found to fit the BoxCollider to.", this);
            return;
        }

        box.center = local.center;
        box.size = local.size;
        box.isTrigger = false;
    }

    private static void EncapsulateMeshBounds(Bounds meshBounds, Transform meshTransform, Matrix4x4 worldToLocal, ref Bounds acc, ref bool has)
    {
        Vector3 c = meshBounds.center;
        Vector3 e = meshBounds.extents;

        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = c + new Vector3(
                (i & 1) == 0 ? -e.x : e.x,
                (i & 2) == 0 ? -e.y : e.y,
                (i & 4) == 0 ? -e.z : e.z);

            Vector3 localPoint = worldToLocal.MultiplyPoint3x4(meshTransform.TransformPoint(corner));

            if (!has) { acc = new Bounds(localPoint, Vector3.zero); has = true; }
            else acc.Encapsulate(localPoint);
        }
    }

    private void SetupLiftButton()
    {
        if (liftButton == null && createLiftButtonIfMissing && returnPoint != null)
        {
            liftButton = CreateLiftButton();
            ownsLiftButton = true;
        }

        if (liftButton == null) return;

        liftButton.onClick.AddListener(LiftUp);

        if (liftButtonRoot == null)
            liftButtonRoot = liftButton.gameObject;

        UpdateLiftButton();
    }

    // Small world-space button (24 x 8 cm) that XR controllers can press through the scene's XRUIInputModule.
    private Button CreateLiftButton()
    {
        liftButtonRoot = new GameObject(name + " Lift Button", typeof(RectTransform), typeof(Canvas), typeof(TrackedDeviceGraphicRaycaster));

        Canvas canvas = liftButtonRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        RectTransform canvasRect = liftButtonRoot.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(240f, 80f);
        liftButtonRoot.transform.localScale = Vector3.one * 0.001f;

        GameObject buttonObject = new GameObject("Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(liftButtonRoot.transform, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = Vector2.zero;
        buttonRect.anchorMax = Vector2.one;
        buttonRect.offsetMin = Vector2.zero;
        buttonRect.offsetMax = Vector2.zero;

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.85f, 0.68f, 0.25f, 0.95f);

        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;

        GameObject textObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(buttonObject.transform, false);

        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = textObject.GetComponent<TextMeshProUGUI>();
        label.text = liftButtonLabel;
        label.fontSize = 30f;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.black;
        label.raycastTarget = false;
        UiLocalizer.Attach(label.gameObject);

        return button;
    }

    // Visible only when pressing it would work, and kept above the stand facing the player.
    private void UpdateLiftButton()
    {
        if (liftButtonRoot == null) return;

        bool canLift = state == ArtifactState.Resting && (!requireZonePermission || zoneAllowsInteraction);

        if (liftButtonRoot.activeSelf != canLift)
            liftButtonRoot.SetActive(canLift);

        // A designed button keeps its own placement; only the generated one follows the stand.
        if (!canLift || !ownsLiftButton || returnPoint == null)
            return;

        if (playerCamera == null && Camera.main != null)
            playerCamera = Camera.main.transform;

        liftButtonRoot.transform.position = returnPoint.position + Vector3.up * liftButtonHeight;

        if (playerCamera != null)
        {
            Vector3 away = liftButtonRoot.transform.position - playerCamera.position;
            away.y = 0f;

            if (away.sqrMagnitude > 0.001f)
                liftButtonRoot.transform.rotation = Quaternion.LookRotation(away);
        }
    }
}
