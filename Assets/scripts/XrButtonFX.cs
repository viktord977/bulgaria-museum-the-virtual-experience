using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class XRButtonFX : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerClickHandler
{
    [Header("Visual")]
    [SerializeField] private Image targetBackground;  // Button background Image
    [SerializeField, Range(0f, 1f)] private float baseAlpha = 0.35f;
    [SerializeField, Range(0f, 1f)] private float hoverAlpha = 0.65f;
    [SerializeField, Range(0f, 1f)] private float pressedAlpha = 0.85f;
    [SerializeField] private float lerpSpeed = 14f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;   // shared MenuAudio source
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip clickClip;

    private Button button;
    private float targetAlpha;
    private bool isHovering;

    private void Awake()
    {
        button = GetComponent<Button>();

        if (!targetBackground)
            targetBackground = GetComponent<Image>();

        targetAlpha = baseAlpha;
        ApplyAlphaInstant(baseAlpha);
    }

    private void Update()
    {
        if (!targetBackground) return;

        // Smooth fade to target alpha
        var c = targetBackground.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, Time.unscaledDeltaTime * lerpSpeed);
        targetBackground.color = c;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!button.interactable) return;

        isHovering = true;
        targetAlpha = hoverAlpha;

        PlayOneShot(hoverClip, 0.7f);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovering = false;
        targetAlpha = baseAlpha;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!button.interactable) return;

        targetAlpha = pressedAlpha;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!button.interactable) return;

        PlayOneShot(clickClip, 1.0f);

        // After click, return to hover or base
        targetAlpha = isHovering ? hoverAlpha : baseAlpha;
    }

    private void ApplyAlphaInstant(float a)
    {
        if (!targetBackground) return;
        var c = targetBackground.color;
        c.a = a;
        targetBackground.color = c;
    }

    private void PlayOneShot(AudioClip clip, float volumeScale)
    {
        if (!audioSource || !clip) return;

        float sfx = AudioSettings.Instance ? AudioSettings.Instance.GetSfx() : 1f;
        audioSource.PlayOneShot(clip, volumeScale * sfx);
    }

}
