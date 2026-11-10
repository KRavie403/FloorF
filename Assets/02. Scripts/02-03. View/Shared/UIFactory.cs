using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class UIFactory
{
    public static readonly Color PANEL_COLOR = new Color(0.1f, 0.11f, 0.15f, 0.85f);
    public static readonly Color BUTTON_COLOR = new Color(0.2f, 0.23f, 0.3f, 1f);
    public static readonly Color INK_COLOR = new Color(0.22f, 0.14f, 0.07f, 1f);
    public static readonly Color CREAM_COLOR = new Color(1f, 0.93f, 0.75f, 1f);

    private const float BUTTON_SLICE_SCALE = 2.4f;
    private const float PANEL_SLICE_SCALE = 3.4f;
    private const float BUTTON_TEXT_SIDE_RATIO = 0.3f;
    private const float SLIDER_HANDLE_SIZE = 30f;
    private const float SLIDER_HEIGHT = 20f;
    private const float BUTTON_TEXT_TOP_RATIO = 0.22f;

    private static readonly Color SLIDER_TRACK_COLOR = new Color(0.32f, 0.2f, 0.1f, 1f);
    private static readonly Color SLIDER_FILL_COLOR = new Color(0.86f, 0.64f, 0.22f, 1f);

    private static Sprite _buttonSprite;
    private static Sprite _panelSprite;
    private static Sprite _roundSprite;
    private static TMP_FontAsset _displayFont;
    private static TMP_FontAsset _digitFont;

    public static Color ButtonColor => _buttonSprite != null ? Color.white : BUTTON_COLOR;

    public static void InitSkin(Sprite buttonSprite, Sprite panelSprite, Sprite roundSprite, TMP_FontAsset displayFont, TMP_FontAsset digitFont)
    {
        _buttonSprite = buttonSprite;
        _panelSprite = panelSprite;
        _roundSprite = roundSprite;
        _displayFont = displayFont;
        _digitFont = digitFont;
    }

    public static void SetDisplayFont(TMP_Text label)
    {
        if (_displayFont != null)
        {
            label.font = _displayFont;
        }
    }

    public static void SetDigitFont(TMP_Text label)
    {
        if (_digitFont != null)
        {
            label.font = _digitFont;
        }
    }

    public static bool SetPanelSkin(Image image)
    {
        if (_panelSprite == null)
        {
            return false;
        }

        image.sprite = _panelSprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = PANEL_SLICE_SCALE;
        image.color = Color.white;
        return true;
    }

    public static void SetRoundSkin(Button button)
    {
        if (_roundSprite == null)
        {
            return;
        }

        Image image = button.GetComponent<Image>();
        image.sprite = _roundSprite;
        image.type = Image.Type.Simple;
        image.preserveAspect = true;
        image.color = Color.white;
        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        label.color = INK_COLOR;
        label.margin = Vector4.zero;
        SetDigitFont(label);
    }

    public static RectTransform CreateRect(Transform parent, string name)
    {
        GameObject target = new GameObject(name, typeof(RectTransform));
        target.transform.SetParent(parent, false);
        return (RectTransform)target.transform;
    }

    public static void SetRect(RectTransform rect, Vector2 anchor, Vector2 position, Vector2 size)
    {
        rect.anchorMin = anchor;
        rect.anchorMax = anchor;
        rect.pivot = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        FitButtonSkin(rect, size.y);
    }

    public static void ScaleButtonBorder(Button button, float scale)
    {
        Image image = button.GetComponent<Image>();
        if (image.sprite == _buttonSprite && _buttonSprite != null)
        {
            image.pixelsPerUnitMultiplier *= scale;
        }
    }

    public static Image CreatePlaque(Transform parent, string name)
    {
        Image plaque = CreatePanel(parent, name, _buttonSprite != null ? Color.white : BUTTON_COLOR);
        plaque.raycastTarget = false;
        if (_buttonSprite != null)
        {
            plaque.sprite = _buttonSprite;
            plaque.type = Image.Type.Sliced;
        }

        return plaque;
    }

    private static void FitButtonSkin(RectTransform rect, float height)
    {
        if (_buttonSprite == null || height <= 0f)
        {
            return;
        }

        Image image = rect.GetComponent<Image>();
        if (image == null || image.sprite != _buttonSprite)
        {
            return;
        }

        image.pixelsPerUnitMultiplier = _buttonSprite.rect.height / height;
        TextMeshProUGUI label = rect.GetComponentInChildren<TextMeshProUGUI>();
        if (label == null)
        {
            return;
        }

        float side = height * BUTTON_TEXT_SIDE_RATIO;
        label.margin = new Vector4(side, height * BUTTON_TEXT_TOP_RATIO, side, height * BUTTON_TEXT_TOP_RATIO);
    }

    public static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static Image CreatePanel(Transform parent, string name, Color color)
    {
        RectTransform rect = CreateRect(parent, name);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    public static TextMeshProUGUI CreateText(Transform parent, string name, string text, float size, TextAlignmentOptions alignment)
    {
        RectTransform rect = CreateRect(parent, name);
        Stretch(rect);
        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.alignment = alignment;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    public static Button CreateButton(Transform parent, string name, string label, float fontSize, UnityAction onClick, bool hasClickSound = true)
    {
        Image image = CreatePanel(parent, name, BUTTON_COLOR);
        Button button = image.gameObject.AddComponent<Button>();
        if (hasClickSound)
        {
            button.onClick.AddListener(PlayClick);
        }

        button.onClick.AddListener(onClick);
        TextMeshProUGUI text = CreateText(image.transform, "Label", label, fontSize, TextAlignmentOptions.Center);
        if (_buttonSprite != null)
        {
            image.sprite = _buttonSprite;
            image.type = Image.Type.Sliced;
            image.pixelsPerUnitMultiplier = BUTTON_SLICE_SCALE;
            image.color = Color.white;
            text.color = CREAM_COLOR;
            text.margin = new Vector4(18f, 6f, 18f, 6f);
            text.enableAutoSizing = true;
            text.fontSizeMin = fontSize * 0.5f;
            text.fontSizeMax = fontSize;
        }

        return button;
    }

    private static void PlayClick()
    {
        if (AudioDirector.HasInstance)
        {
            AudioDirector.Instance.Play(ESound.UIClick);
        }
    }

    public static Slider CreateSlider(Transform parent, string name, float value, UnityAction<float> onChanged)
    {
        GameObject sliderObject = DefaultControls.CreateSlider(new DefaultControls.Resources());
        sliderObject.name = name;
        sliderObject.transform.SetParent(parent, false);
        Slider slider = sliderObject.GetComponent<Slider>();
        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = value;
        slider.onValueChanged.AddListener(onChanged);
        Image track = sliderObject.transform.Find("Background").GetComponent<Image>();
        track.sprite = TempCapsuleSprite.Get();
        track.type = Image.Type.Sliced;
        track.color = SLIDER_TRACK_COLOR;
        Image fill = sliderObject.transform.Find("Fill Area/Fill").GetComponent<Image>();
        fill.sprite = TempCapsuleSprite.Get();
        fill.type = Image.Type.Sliced;
        fill.color = SLIDER_FILL_COLOR;
        RectTransform fillArea = (RectTransform)sliderObject.transform.Find("Fill Area");
        fillArea.offsetMin = new Vector2(3f, 3f);
        fillArea.offsetMax = new Vector2(-3f, -3f);
        ((RectTransform)fill.transform).sizeDelta = Vector2.zero;
        Image handle = sliderObject.transform.Find("Handle Slide Area/Handle").GetComponent<Image>();
        handle.sprite = _roundSprite != null ? _roundSprite : TempCircleSprite.Get();
        handle.color = _roundSprite != null ? Color.white : SLIDER_FILL_COLOR;
        handle.preserveAspect = true;
        ((RectTransform)handle.transform).sizeDelta = new Vector2(SLIDER_HANDLE_SIZE, SLIDER_HANDLE_SIZE - SLIDER_HEIGHT);
        return slider;
    }

    public static void SetButtonLabel(Button button, string label)
    {
        button.GetComponentInChildren<TextMeshProUGUI>().text = label;
    }
}
