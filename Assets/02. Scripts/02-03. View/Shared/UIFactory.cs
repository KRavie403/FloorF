using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class UIFactory
{
    public static readonly Color PANEL_COLOR = new Color(0.1f, 0.11f, 0.15f, 0.85f);
    public static readonly Color BUTTON_COLOR = new Color(0.2f, 0.23f, 0.3f, 1f);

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
        CreateText(image.transform, "Label", label, fontSize, TextAlignmentOptions.Center);
        return button;
    }

    private static void PlayClick()
    {
        if (AudioDirector.HasInstance)
        {
            AudioDirector.Instance.Play(ESound.UIClick);
        }
    }

    public static void SetButtonLabel(Button button, string label)
    {
        button.GetComponentInChildren<TextMeshProUGUI>().text = label;
    }
}
