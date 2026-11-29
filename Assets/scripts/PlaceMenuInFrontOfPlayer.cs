using UnityEngine;

public class PlaceMenuInFrontOfPlayer : MonoBehaviour
{
    [SerializeField] private Transform head;     // Main Camera (HMD)
    [SerializeField] private float distance = 1.5f;
    [SerializeField] private float height = 1.5f;
    [SerializeField] private bool facePlayer = true;

    void Start()
    {
        if (!head) head = Camera.main ? Camera.main.transform : null;
        if (!head) return;

        // Forward on the horizontal plane (ignore looking up/down)
        Vector3 fwd = head.forward;
        fwd.y = 0f;
        fwd.Normalize();

        transform.position = new Vector3(head.position.x, height, head.position.z) + fwd * distance;

        if (facePlayer)
        {
            Vector3 look = head.position;
            look.y = transform.position.y;
            transform.LookAt(look);
        }
    }
}
