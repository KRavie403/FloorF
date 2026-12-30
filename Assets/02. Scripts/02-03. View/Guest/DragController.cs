using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DragController : MonoBehaviourSingleton<DragController>
{
    private const float PICK_VOLUME = 0.45f;
    private const float RAY_DISTANCE = 100f;

    private HotelView _hotelView;
    private RectTransform _ghost;
    private TextMeshProUGUI _ghostLabel;
    private float _ghostFontMax;
    private Image _ghostPortrait;
    private GuestPortraits _portraits;
    private int _guestIndex = -1;

    public bool IsDragging => _guestIndex >= 0;

    public void Init(HotelView hotelView, RectTransform ghost, Image ghostPortrait, GuestPortraits portraits)
    {
        _hotelView = hotelView;
        _ghost = ghost;
        _ghostLabel = ghost.GetComponentInChildren<TextMeshProUGUI>();
        _ghostFontMax = _ghostLabel.fontSizeMax;
        _ghostPortrait = ghostPortrait;
        _portraits = portraits;
        _ghost.gameObject.SetActive(false);
    }

    public void BeginDrag(int guestIndex, Vector2 screenPosition)
    {
        GameFlow flow = GameFlow.Instance;
        if (!flow.IsPlanning || guestIndex < 0 || guestIndex != flow.State.NextGuestIndex)
        {
            return;
        }

        _guestIndex = guestIndex;
        AudioDirector.Instance.Play(ESound.GuestPick, 1f, PICK_VOLUME);
        GuestDef guest = flow.Night.Guests[guestIndex];
        bool isKorean = Localization.Instance.Language == ELanguage.Korean;
        _ghostLabel.fontSizeMax = isKorean ? _ghostFontMax * UI_GuestCard.KOREAN_FONT_SCALE : _ghostFontMax;
        _ghostLabel.text = GuestLabels.GetCardText(guest);
        _ghostPortrait.sprite = _portraits.Get(guest, guestIndex);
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
        _hotelView.SetPreview(_guestIndex, FindRoom(screenPosition));
    }

    public void EndDrag(Vector2 screenPosition)
    {
        if (!IsDragging)
        {
            return;
        }

        RoomView room = FindRoom(screenPosition);
        _guestIndex = -1;
        _ghost.gameObject.SetActive(false);
        _hotelView.SetPreview(-1, null);
        if (room != null)
        {
            GameFlow.Instance.TryCheckIn(room.RoomIndex);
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
        if (room == null || !room.IsOpen || GameFlow.Instance.State.IsOccupied(room.RoomIndex))
        {
            return null;
        }

        return room;
    }
}
