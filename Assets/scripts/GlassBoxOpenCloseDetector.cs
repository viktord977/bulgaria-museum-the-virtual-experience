using System.Collections;
using UnityEngine;

public class GlassBoxOpenCloseDetector : MonoBehaviour
{
    [Header("Glass Object To Move")]
    [SerializeField] private Transform glassPart;

    [Header("Closed Transform")]
    [SerializeField] private Vector3 closedLocalPosition;
    [SerializeField] private Vector3 closedLocalRotation;

    [Header("Open Transform")]
    [SerializeField] private Vector3 openLocalPosition;
    [SerializeField] private Vector3 openLocalRotation;

    [Header("Animation")]
    [SerializeField] private float animationDuration = 1.5f;
    [SerializeField] private string playerTag = "Player";

    [Header("Artifact")]
    [SerializeField] private MuseumArtifactReturnOnly artifact;

    private Coroutine animationRoutine;
    private bool boxFullyOpen = false;
    private bool playerInside = false;

    private void Start()
    {
        // The vase model was replaced and this link was lost once; recover it if there is a single artifact.
        if (artifact == null)
        {
            artifact = FindFirstObjectByType<MuseumArtifactReturnOnly>();

            if (artifact != null)
                Debug.LogWarning($"{name}: 'Artifact' was not assigned, using {artifact.name}. Assign it in the Inspector.", this);
        }

        if (glassPart == null)
        {
            Debug.LogError($"{name}: GlassBoxOpenCloseDetector has no Glass Part assigned.", this);
            return;
        }

        glassPart.localPosition = closedLocalPosition;
        glassPart.localEulerAngles = closedLocalRotation;

        boxFullyOpen = false;
        playerInside = false;

        if (artifact != null)
            artifact.SetGrabbable(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInside = true;
        boxFullyOpen = false;

        if (artifact != null)
            artifact.SetGrabbable(false);

        PlayAnimation(openLocalPosition, openLocalRotation, true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playerInside = false;
        boxFullyOpen = false;

        if (artifact != null)
        {
            artifact.SetGrabbable(false);
            artifact.ReturnToOriginalPosition();
        }

        PlayAnimation(closedLocalPosition, closedLocalRotation, false);
    }

    private void PlayAnimation(Vector3 targetPosition, Vector3 targetRotation, bool opening)
    {
        if (glassPart == null) return;

        if (animationRoutine != null)
            StopCoroutine(animationRoutine);

        animationRoutine = StartCoroutine(AnimateGlass(targetPosition, targetRotation, opening));
    }

    private IEnumerator AnimateGlass(Vector3 targetPosition, Vector3 targetRotation, bool opening)
    {
        Vector3 startPosition = glassPart.localPosition;
        Quaternion startRotation = glassPart.localRotation;
        Quaternion targetRotationQ = Quaternion.Euler(targetRotation);

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / animationDuration;

            glassPart.localPosition = Vector3.Lerp(startPosition, targetPosition, t);
            glassPart.localRotation = Quaternion.Slerp(startRotation, targetRotationQ, t);

            yield return null;
        }

        glassPart.localPosition = targetPosition;
        glassPart.localRotation = targetRotationQ;

        boxFullyOpen = opening;

        if (artifact != null)
        {
            artifact.SetGrabbable(boxFullyOpen && playerInside);
        }
    }

    public bool IsBoxFullyOpen()
    {
        return boxFullyOpen;
    }
}