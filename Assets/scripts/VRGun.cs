using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class VRGun : MonoBehaviour
{
    public enum GrabMode
    {
        BothHands,
        RightHandOnly
    }

    [Header("Grab Settings")]
    [SerializeField] private GrabMode grabMode = GrabMode.BothHands;
    [SerializeField] private Transform rightHandInteractor;

    [Header("Shooting")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireRate = 0.25f;

    [Header("Effects")]
    [SerializeField] private ParticleSystem muzzleFlash;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip gunShotSound;

    private XRGrabInteractable grabInteractable;
    private float nextFireTime = 0f;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        grabInteractable.selectEntered.AddListener(OnGrabbed);
        grabInteractable.activated.AddListener(OnShootPressed);
    }

    private void OnDestroy()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrabbed);
        grabInteractable.activated.RemoveListener(OnShootPressed);
    }

   private void OnGrabbed(SelectEnterEventArgs args)
{
    if (grabMode == GrabMode.RightHandOnly)
    {
        Transform interactor = args.interactorObject.transform;

        if (interactor != rightHandInteractor)
        {
            grabInteractable.interactionManager.SelectExit(args.interactorObject, grabInteractable);
            return;
        }
    }

    // Force correct local rotation while held
    transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
}

    private void OnShootPressed(ActivateEventArgs args)
    {
        Shoot();
    }

    private void Shoot()
    {
        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + fireRate;

        if (muzzleFlash != null)
            muzzleFlash.Play();

        if (audioSource != null && gunShotSound != null)
            audioSource.PlayOneShot(gunShotSound);
    }
}