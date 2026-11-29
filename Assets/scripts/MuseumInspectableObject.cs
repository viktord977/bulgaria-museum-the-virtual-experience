using UnityEngine;

public class MuseumInspectableObject : MonoBehaviour
{
    [Header("Points")]
    [SerializeField] private Transform standPoint;
    [SerializeField] private Transform inspectPoint;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotateSpeed = 120f;
    [SerializeField] private float stopDistance = 0.01f;
    [SerializeField] private float stopAngle = 1f;

    [Header("Optional floating feel")]
    [SerializeField] private float floatHeightOffset = 0.08f;

    [Header("Physics")]
    [SerializeField] private Rigidbody rb;

    private bool isInspecting = false;
    private bool isMoving = false;
    private Vector3 targetPosition;
    private Quaternion targetRotation;

    private void Awake()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (standPoint != null)
        {
            transform.position = standPoint.position;
            transform.rotation = standPoint.rotation;
        }
    }

    private void Update()
    {
        if (isMoving)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * moveSpeed);

            float posDistance = Vector3.Distance(transform.position, targetPosition);
            float rotDistance = Quaternion.Angle(transform.rotation, targetRotation);

            if (posDistance < stopDistance && rotDistance < stopAngle)
            {
                transform.position = targetPosition;
                transform.rotation = targetRotation;
                isMoving = false;
            }
        }

        if (isInspecting)
        {
            float rotateX = Input.GetAxis("Mouse X") * rotateSpeed * Time.deltaTime;
            transform.Rotate(Vector3.up, -rotateX, Space.World);
        }
    }

    public void ToggleInspect()
    {
        if (isInspecting)
            ReturnToStand();
        else
            MoveToInspect();
    }

    public void MoveToInspect()
    {
        if (inspectPoint == null) return;

        isInspecting = true;
        isMoving = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        targetPosition = inspectPoint.position + inspectPoint.up * floatHeightOffset;
        targetRotation = inspectPoint.rotation;
    }

    public void ReturnToStand()
    {
        if (standPoint == null) return;

        isInspecting = false;
        isMoving = true;

        targetPosition = standPoint.position;
        targetRotation = standPoint.rotation;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    public void ForceReturnToStand()
    {
        if (standPoint == null) return;

        isInspecting = false;
        isMoving = false;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        transform.position = standPoint.position;
        transform.rotation = standPoint.rotation;
    }
}