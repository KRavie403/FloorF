using TMPro;
using UnityEngine;

public class DragController : MonoBehaviourSingleton<DragController>
{
    private const float RAY_DISTANCE = 100f;

    private HotelView _hotelView;
    private RectTransform _queueArea;
    private RectTransform _ghost;
    private TextMeshProUGUI _ghostLabel;
    private int _guestIndex = -1;
    private RoomView _hoverRoom;

    public bool IsDragging => _guestIndex >= 0;

    public void Init(HotelView hotelView, RectTransform queueArea, RectTransform ghost)
    {
        _hotelView = hotelView;
        _queueArea = queueArea;
        _ghost = ghost;
        _ghostLabel = ghost.GetComponentInChildren<TextMeshProUGUI>();
        _ghost.gameObject.SetActive(false);
    }

    public void BeginDrag(int guestIndex, Vector2 screenPosition)
    {
        GameFlow flow = GameFlow.Instance;
        if (!flow.IsPlanning || guestIndex < 0)
        {
            return;
        }

        _guestIndex = guestIndex;
        _ghostLabel.text = GuestLabels.GetCardText(flow.Night.Guests[guestIndex]);
        _ghost.gameObject.SetActive(true);
        Drag(screenPosition);
    }

    public void Drag(Vector2 screenPosition)
    {
        if (!IsDragging)
        {
            return;
        }

        _ghost.position = screenPosition;
        _hoverRoom = FindRoom(screenPosition);
        _hotelView.SetPreview(_guestIndex, _hoverRoom);
    }

    public void EndDrag(Vector2 screenPosition)
    {
        if (!IsDragging)
        {
            return;
        }

        int guestIndex = _guestIndex;
        RoomView room = FindRoom(screenPosition);
        _guestIndex = -1;
        _hoverRoom = null;
        _ghost.gameObject.SetActive(false);
        _hotelView.SetPreview(-1, null);

        if (room != null)
        {
            GameFlow.Instance.TryAssign(guestIndex, room.RoomIndex);
            return;
        }

        if (RectTransformUtility.RectangleContainsScreenPoint(_queueArea, screenPosition, null))
        {
            GameFlow.Instance.TryUnassign(guestIndex);
        }
    }

    private RoomView FindRoom(Vector2 screenPosition)
    {
        Ray ray = _hotelView.MainCamera.ScreenPointToRay(screenPosition);
        if (!Physics.Raycast(ray, out RaycastHit hit, RAY_DISTANCE))
        {
            return null;
        }

        RoomView room = hit.collider.GetComponentInParent<RoomView>();
        return room != null && room.IsOpen ? room : null;
    }
}
