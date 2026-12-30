using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_GuestCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler
{
    public const float CARD_PIXELS_PER_UNIT_MULTIPLIER = 2.5f;
    public const float PORTRAIT_WIDTH_RATIO = 0.36f;
    private const float TAG_HEIGHT = 18f;
    private const float LABEL_RIGHT_MARGIN = 30f;
    public const float KOREAN_FONT_SCALE = 0.85f;

    public static readonly Color TEXT_COLOR = new Color(0.24f, 0.15f, 0.08f);

    private static readonly Color CURRENT_COLOR = Color.white;
    private static readonly Color NEXT_COLOR = new Color(0.72f, 0.72f, 0.72f, 1f);
    private static readonly Color TAG_COLOR = new Color(1f, 0.85f, 0.4f);

    private int _guestIndex = -1;
    private bool _isDraggable;
    private GuestPortraits _portraits;
    private Image _background;
    private Image _portrait;
    private TextMeshProUGUI _label;
    private TextMeshProUGUI _tag;
    private float _fontSize;

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_isDraggable)
        {
            DragController.Instance.BeginDrag(_guestIndex, eventData.position);
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        DragController.Instance.Drag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragController.Instance.EndDrag(eventData.position);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_isDraggable)
        {
            CursorController.Instance.SetHover(ECursor.Point);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorController.Instance.ClearHover(ECursor.Point);
    }

    private void OnDisable()
    {
        if (CursorController.HasInstance)
        {
            ClearCursorHover();
        }
    }

    public void Init(string tagKey, float fontSize, Sprite cardSprite, GuestPortraits portraits)
    {
        _portraits = portraits;
        _fontSize = fontSize;
        _background = gameObject.AddComponent<Image>();
        SetCardSprite(_background, cardSprite);
        _portrait = CreatePortrait(transform);
        _label = UIFactory.CreateText(transform, "GuestText", "", fontSize, TextAlignmentOptions.Center);
        _label.rectTransform.anchorMin = new Vector2(PORTRAIT_WIDTH_RATIO, 0f);
        _label.margin = new Vector4(0f, 10f, LABEL_RIGHT_MARGIN, 20f);
        _label.textWrappingMode = TextWrappingModes.NoWrap;
        _label.enableAutoSizing = true;
        _label.fontSizeMin = 10f;
        _label.fontSizeMax = fontSize;
        _label.color = TEXT_COLOR;
        _tag = UIFactory.CreateText(transform, "CardTag", "", 14f, TextAlignmentOptions.Bottom);
        LocalizedText.Attach(_tag, tagKey);
        RectTransform tagRect = _tag.rectTransform;
        tagRect.anchorMin = new Vector2(0f, 1f);
        tagRect.anchorMax = Vector2.one;
        tagRect.pivot = new Vector2(0.5f, 0f);
        tagRect.sizeDelta = new Vector2(0f, TAG_HEIGHT);
        tagRect.anchoredPosition = Vector2.zero;
        _tag.fontStyle = FontStyles.Bold;
        _tag.color = TAG_COLOR;
    }

    public void SetTextDrop(float drop)
    {
        Vector4 margin = _label.margin;
        _label.margin = new Vector4(margin.x, margin.y + drop, margin.z, margin.w - drop);
    }

    public void SetTagColor(Color color)
    {
        _tag.color = color;
    }

    public void SetGuest(int guestIndex, GuestDef guest, bool isDraggable)
    {
        _guestIndex = guestIndex;
        _isDraggable = isDraggable;
        gameObject.SetActive(guest != null);
        if (guest is null)
        {
            return;
        }

        _label.fontSizeMax = Localization.Instance.Language == ELanguage.Korean ? _fontSize * KOREAN_FONT_SCALE : _fontSize;
        _label.text = GuestLabels.GetCardText(guest);
        _portrait.sprite = _portraits.Get(guest, guestIndex);
        _background.color = isDraggable ? CURRENT_COLOR : NEXT_COLOR;
        _portrait.color = isDraggable ? CURRENT_COLOR : NEXT_COLOR;
        _label.alpha = isDraggable ? 1f : 0.7f;
    }

    private void ClearCursorHover()
    {
        CursorController.Instance.ClearHover(ECursor.Point);
    }

    public static void SetCardSprite(Image image, Sprite cardSprite)
    {
        image.sprite = cardSprite;
        image.type = Image.Type.Sliced;
        image.pixelsPerUnitMultiplier = CARD_PIXELS_PER_UNIT_MULTIPLIER;
    }

    public static Image CreatePortrait(Transform parent)
    {
        RectTransform rect = UIFactory.CreateRect(parent, "Portrait");
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(PORTRAIT_WIDTH_RATIO, 1f);
        rect.offsetMin = new Vector2(8f, 6f);
        rect.offsetMax = new Vector2(0f, -6f);
        Image portrait = rect.gameObject.AddComponent<Image>();
        portrait.preserveAspect = true;
        portrait.raycastTarget = false;
        return portrait;
    }
}
