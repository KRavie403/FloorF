using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_GuestCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private static readonly Color WAITING_COLOR = new Color(0.22f, 0.36f, 0.62f, 1f);
    private static readonly Color ASSIGNED_COLOR = new Color(0.2f, 0.22f, 0.26f, 0.9f);

    private int _guestIndex;
    private Image _background;
    private TextMeshProUGUI _label;
    private TextMeshProUGUI _roomLabel;

    public void OnBeginDrag(PointerEventData eventData)
    {
        DragController.Instance.BeginDrag(_guestIndex, eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        DragController.Instance.Drag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragController.Instance.EndDrag(eventData.position);
    }

    public void Init(int guestIndex, GuestDef guest, float fontSize)
    {
        _guestIndex = guestIndex;
        _background = gameObject.AddComponent<Image>();
        _label = UIFactory.CreateText(transform, "GuestText", GuestLabels.GetCardText(guest), fontSize, TextAlignmentOptions.Center);
        _label.margin = new Vector4(4f, 2f, 4f, 2f);
        _label.enableAutoSizing = true;
        _label.fontSizeMin = 9f;
        _label.fontSizeMax = fontSize;
        _roomLabel = UIFactory.CreateText(transform, "RoomText", "", fontSize * 0.8f, TextAlignmentOptions.TopRight);
        _roomLabel.margin = new Vector4(4f, 2f, 4f, 2f);
        _roomLabel.color = new Color(1f, 0.85f, 0.4f);
    }

    public void Refresh(string roomText)
    {
        bool isAssigned = !string.IsNullOrEmpty(roomText);
        _background.color = isAssigned ? ASSIGNED_COLOR : WAITING_COLOR;
        _label.alpha = isAssigned ? 0.55f : 1f;
        _roomLabel.text = roomText;
    }
}
