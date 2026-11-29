using UnityEngine;

public class DoorAnimationController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private string animationStateName = "Open"; // name of animation
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        // Play forward (open)
        animator.speed = 1f;
        animator.Play(animationStateName, 0, 0f);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        // Play backwards (close)
        animator.speed = -1f;
        animator.Play(animationStateName, 0, 1f);
    }
}