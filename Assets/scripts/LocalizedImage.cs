using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Swaps a button picture with English lettering for its Bulgarian version
/// from Resources/Localization.
/// </summary>
public class LocalizedImage : MonoBehaviour
{
    private Image image;
    private Sprite english;
    private Sprite bulgarian;
    private LanguageManager manager;

    private void OnEnable()
    {
        manager = LanguageManager.Instance;
        if (manager != null)
            manager.OnLanguageChanged.AddListener(Apply);

        Apply();
    }

    private void OnDisable()
    {
        if (manager != null)
            manager.OnLanguageChanged.RemoveListener(Apply);
    }

    private void Apply()
    {
        if (image == null)
        {
            image = GetComponent<Image>();
            if (image == null || image.sprite == null) return;

            english = image.sprite;
            Texture2D picture = Resources.Load<Texture2D>("Localization/" + english.texture.name);
            if (picture == null) return;

            bulgarian = Sprite.Create(picture, new Rect(0f, 0f, picture.width, picture.height),
                new Vector2(0.5f, 0.5f), english.pixelsPerUnit);
        }

        if (bulgarian != null)
            image.sprite = UiLocalizer.IsBulgarian ? bulgarian : english;
    }
}
