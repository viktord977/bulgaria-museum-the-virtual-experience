using TMPro;
using UnityEngine;

/// <summary>Keeps one TextMeshPro text in the selected language.</summary>
public class LocalizedText : MonoBehaviour
{
    private TMP_Text label;
    private TMP_FontAsset originalFont;
    private string originalText;
    private string shownText;
    private bool originalAutoSize;
    private float originalSize;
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
        if (label == null)
        {
            label = GetComponent<TMP_Text>();
            if (label == null) return;

            originalFont = label.font;
            originalAutoSize = label.enableAutoSizing;
            originalSize = label.fontSize;
        }

        // Another script may have written a new text since the last call.
        if (label.text != shownText)
            originalText = label.text;

        bool bulgarian = UiLocalizer.IsBulgarian;

        // The decorative fonts have no Cyrillic letters, so use the default font.
        TMP_FontAsset font = bulgarian ? TMP_Settings.defaultFontAsset : originalFont;
        if (font != null && label.font != font)
            label.font = font;

        shownText = UiLocalizer.Translate(originalText);
        bool translated = shownText != originalText;

        // Bulgarian titles are longer, so let them shrink to fit their box.
        label.enableAutoSizing = translated || originalAutoSize;
        if (translated && !originalAutoSize)
        {
            label.fontSizeMax = originalSize;
            label.fontSizeMin = originalSize * 0.4f;
        }
        else if (!originalAutoSize)
        {
            label.fontSize = originalSize;
        }

        label.text = shownText;
    }
}
