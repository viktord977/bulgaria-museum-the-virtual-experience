using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class MuseumArtifactLiftReturn : MonoBehaviour
{
    [Header("Points")]
    [SerializeField] private Transform standPoint;

    [Header("Lift Settings")]
    [SerializeField] private float liftHeight = 0.12f;
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationSpeed = 3.5f;

    [Header("Glass Box")]
    [SerializeField] private GlassBoxOpenCloseDetector glassBoxDetector;
    [SerializeField] private bool requireBoxFullyOpen = true;

    [Header("Components")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private Rigidbody rb;
    [SerializeField] private Collider[] collidersToToggle;

    private Vector3 standPosition;
    private Quaternion standRotation;
    private Vector3 raisedPosition;

    private bool isUp = false;
    private bool isMoving = false;
    private bool hasBeenGrabbed = false;

    private Coroutine moveRoutine;
    private Coroutine waitForBoxRoutine;

    private void Awake()
    {
        if (grabInteractable == null)
            grabInteractable = GetComponent<XRGrabInteractable>();

        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (collidersToToggle == null || collidersToToggle.Length == 0)
            collidersToToggle = GetComponents<Collider>();

        if (standPoint != null)
        {
            standPosition = standPoint.position;
            standRotation = standPoint.rotation;
        }
        else
        {
            standPosition = transform.position;
            standRotation = transform.rotation;
        }

        raisedPosition = standPosition + Vector3.up * liftHeight;

        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrabbed);
            grabInteractable.selectExited.AddListener(OnDropped);
        }

        MoveInstantToStand();
    }

    private void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
            grabInteractable.selectExited.RemoveListener(OnDropped);
        }
    }

    public void LiftUp()
    {
        if (isMoving || isUp) return;

        isUp = true;
        hasBeenGrabbed = false;

        DisableInteraction();
        PrepareForMovement();

        StartMove(raisedPosition, standRotation, OnReachedRaisedPosition);
    }

    public void ReturnToStandSmooth()
    {
        if (isMoving) return;

        ForceReleaseIfHeld();

        isUp = false;
        hasBeenGrabbed = false;

        if (waitForBoxRoutine != null)
            StopCoroutine(waitForBoxRoutine);

        DisableInteraction();
        PrepareForMovement();

        StartMove(standPosition, standRotation, OnReachedStandPosition);
    }

    public void MoveInstantToStand()
    {
        ForceReleaseIfHeld();

        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        if (waitForBoxRoutine != null)
            StopCoroutine(waitForBoxRoutine);

        isMoving = false;
        isUp = false;
        hasBeenGrabbed = false;

        transform.position = standPosition;
        transform.rotation = standRotation;

        DisableInteraction();
        PrepareForMovement();
    }

    private void OnReachedRaisedPosition()
    {
        if (requireBoxFullyOpen)
            waitForBoxRoutine = StartCoroutine(WaitUntilBoxFullyOpen());
        else
            EnableInteractionFloating();
    }

    private IEnumerator WaitUntilBoxFullyOpen()
    {
        DisableInteraction();

        while (glassBoxDetector != null && !glassBoxDetector.IsBoxFullyOpen())
            yield return null;

        waitForBoxRoutine = null;

        if (isUp && !isMoving)
            EnableInteractionFloating();
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (requireBoxFullyOpen && glassBoxDetector != null && !glassBoxDetector.IsBoxFullyOpen())
        {
            ForceReleaseIfHeld();
            return;
        }

        hasBeenGrabbed = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void OnDropped(SelectExitEventArgs args)
    {
        if (!hasBeenGrabbed) return;

        ReturnToStandSmooth();
    }

    private void OnReachedStandPosition()
    {
        DisableInteraction();
        PrepareForMovement();
    }

    private void StartMove(Vector3 targetPosition, Quaternion targetRotation, System.Action onComplete)
    {
        if (moveRoutine != null)
            StopCoroutine(moveRoutine);

        moveRoutine = StartCoroutine(MoveRoutine(targetPosition, targetRotation, onComplete));
    }

    private IEnumerator MoveRoutine(Vector3 targetPosition, Quaternion targetRotation, System.Action onComplete)
    {
        isMoving = true;

        while (Vector3.Distance(transform.position, targetPosition) > 0.005f ||
               Quaternion.Angle(transform.rotation, targetRotation) > 0.5f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
            yield return null;
        }

        transform.position = targetPosition;
        transform.rotation = targetRotation;

        isMoving = false;
        moveRoutine = null;

        onComplete?.Invoke();
    }

    private void PrepareForMovement()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
            rb.useGravity = false;
        }
    }

    private void EnableInteractionFloating()
    {
        ToggleColliders(true);

        if (grabInteractable != null)
            grabInteractable.enabled = true;

        PrepareForMovement();
    }

    private void DisableInteraction()
    {
        if (grabInteractable != null)
            grabInteractable.enabled = false;

        ToggleColliders(false);

        PrepareForMovement();
    }

    private void ToggleColliders(bool state)
    {
        if (collidersToToggle == null) return;

        foreach (Collider col in collidersToToggle)
        {
            if (col != null)
                col.enabled = state;
        }
    }

    private void ForceReleaseIfHeld()
    {
        if (grabInteractable == null) return;
        if (!grabInteractable.isSelected) return;
        if (grabInteractable.interactionManager == null) return;

        var interactor = grabInteractable.firstInteractorSelecting;

        if (interactor != null)
            grabInteractable.interactionManager.SelectExit(interactor, grabInteractable);
    }
}