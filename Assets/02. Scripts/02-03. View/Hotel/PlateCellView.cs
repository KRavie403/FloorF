using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class PlateCellView : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    private static readonly Color PLAIN_COLOR = new Color(0.96f, 0.93f, 0.84f);
    private static readonly Color LUCKY_COLOR = new Color(1f, 0.78f, 0.2f);
    private static readonly Color FEAR_COLOR = new Color(0.92f, 0.32f, 0.3f);
    private static readonly Color LOCKED_COLOR = new Color(0.7f, 0.7f, 0.7f);
    private static readonly Color TEXT_COLOR = new Color(0.12f, 0.1f, 0.08f);
    private static readonly Color CHANGED_TEXT_COLOR = new Color(0.1f, 0.3f, 0.85f);

    private RoomView _room;
    private int _position;
    private Renderer _background;
    private TextMeshPro _label;
    private bool _isHoldPress;

    public void OnPointerClick(PointerEventData eventData)
    {
        // A click that began as a hold on the plate being unscrewed is not a new pick.
        if (_isHoldPress)
        {
            _isHoldPress = false;
            return;
        }

        if (!_room.IsOpen || _room.RoomIndex == GameFlow.Instance.UnscrewRoom)
        {
            return;
        }

        GameFlow.Instance.RequestDigitPick(_room.RoomIndex, _position, eventData.position);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_room.IsOpen)
        {
            CursorController.Instance.SetHover(ECursor.Screwdriver);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        CursorController.Instance.ClearHover(ECursor.Screwdriver);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        _isHoldPress = _room.IsOpen && _room.RoomIndex == GameFlow.Instance.UnscrewRoom;
        if (_isHoldPress)
        {
            GameFlow.Instance.SetUnscrewHeld(_room.RoomIndex, true);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (_room.IsOpen)
        {
            GameFlow.Instance.SetUnscrewHeld(_room.RoomIndex, false);
        }
    }

    public void Init(RoomView room, int position)
    {
        _room = room;
        _position = position;
        _background = GetComponent<Renderer>();
        _label = WorldFactory.CreateText(transform, "Digit", "0", 4f, new Vector3(0f, 0f, -0.02f), new Vector2(1f, 1f));
        _label.transform.localScale = new Vector3(1f / transform.localScale.x, 1f / transform.localScale.y, 1f);
        _label.fontStyle = FontStyles.Bold;
        WorldFactory.SetDigitFont(_label);
    }

    public void Refresh(char value, ECellMark mark, bool isChanged, bool isLocked)
    {
        _label.text = value.ToString();
        _label.color = isChanged ? CHANGED_TEXT_COLOR : TEXT_COLOR;
        WorldFactory.SetColor(_background, GetBackgroundColor(mark, isLocked));
    }

    private static Color GetBackgroundColor(ECellMark mark, bool isLocked)
    {
        switch (mark)
        {
            case ECellMark.Lucky:
                return LUCKY_COLOR;
            case ECellMark.Fear:
                return FEAR_COLOR;
            default:
                return isLocked ? LOCKED_COLOR : PLAIN_COLOR;
        }
    }
}
