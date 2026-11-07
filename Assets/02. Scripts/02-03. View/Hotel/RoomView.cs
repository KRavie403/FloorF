using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class RoomView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    private const float WIDTH = 1.9f;
    private const float HEIGHT = 1.4f;
    private const float DEPTH = 1f;
    private const int MAX_STARS = 3;
    private const float STAR_SIZE = 0.24f;

    private static readonly Color OPEN_COLOR = new Color(0.82f, 0.79f, 0.72f);
    private static readonly Color CLOSED_COLOR = new Color(0.3f, 0.3f, 0.34f);
    private static readonly Color DARK_COLOR = new Color(0.1f, 0.1f, 0.14f);
    private static readonly Color JACKPOT_COLOR = new Color(1f, 0.82f, 0.25f);
    private static readonly Color LUCKY_COLOR = new Color(1f, 0.68f, 0.42f);
    private static readonly Color CALM_COLOR = new Color(0.78f, 0.8f, 0.82f);
    private static readonly Color SCARED_COLOR = new Color(0.85f, 0.18f, 0.2f);
    private static readonly Color GUEST_COLOR = new Color(0.25f, 0.42f, 0.75f);
    private static readonly Color SIDE_COLOR = new Color(0.45f, 0.4f, 0.36f);
    private static readonly Color STAR_ON_COLOR = new Color(1f, 0.82f, 0.2f);
    private static readonly Color STAR_OFF_COLOR = new Color(0.15f, 0.15f, 0.18f, 0.55f);
    private static readonly Color STAR_SCARED_COLOR = new Color(0.85f, 0.2f, 0.2f, 0.85f);

    private Renderer _backWall;
    private PlateView _plate;
    private GameObject _guest;
    private TextMeshPro _guestBadge;
    private TextMeshPro _starLabel;
    private readonly List<SpriteRenderer> _stars = new List<SpriteRenderer>();
    private Transform _starRow;

    public int Floor { get; private set; }
    public int Door { get; private set; }
    public int RoomIndex { get; private set; } = -1;
    public int OccupantIndex { get; private set; } = -1;
    public bool IsOpen => RoomIndex >= 0;

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (IsOpen)
        {
            _plate.SetHover(true);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _plate.SetHover(false);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (OccupantIndex < 0)
        {
            return;
        }

        DragController.Instance.BeginDrag(OccupantIndex, eventData.position);
    }

    public void OnDrag(PointerEventData eventData)
    {
        DragController.Instance.Drag(eventData.position);
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        DragController.Instance.EndDrag(eventData.position);
    }

    public void Init(int floor, int door, Sprite starSprite)
    {
        Floor = floor;
        Door = door;
        BoxCollider area = gameObject.AddComponent<BoxCollider>();
        area.center = new Vector3(0f, HEIGHT / 2f, 0f);
        area.size = new Vector3(WIDTH, HEIGHT, DEPTH);

        _backWall = WorldFactory.CreateBlock(transform, "BackWall", PrimitiveType.Cube, new Vector3(0f, HEIGHT / 2f, DEPTH / 2f), new Vector3(WIDTH, HEIGHT, 0.1f), OPEN_COLOR, false);
        WorldFactory.CreateBlock(transform, "LeftWall", PrimitiveType.Cube, new Vector3(-WIDTH / 2f, HEIGHT / 2f, 0f), new Vector3(0.06f, HEIGHT, DEPTH), SIDE_COLOR, false);
        WorldFactory.CreateBlock(transform, "RightWall", PrimitiveType.Cube, new Vector3(WIDTH / 2f, HEIGHT / 2f, 0f), new Vector3(0.06f, HEIGHT, DEPTH), SIDE_COLOR, false);

        GameObject plate = new GameObject("Plate");
        plate.transform.SetParent(transform, false);
        plate.transform.localPosition = new Vector3(0f, HEIGHT - 0.25f, -DEPTH / 2f - 0.05f);
        _plate = plate.AddComponent<PlateView>();
        _plate.Init(this);

        _guest = new GameObject("Guest");
        _guest.transform.SetParent(transform, false);
        WorldFactory.CreateBlock(_guest.transform, "GuestBody", PrimitiveType.Capsule, new Vector3(-0.35f, 0.35f, 0f), new Vector3(0.32f, 0.32f, 0.32f), GUEST_COLOR, false);
        _guestBadge = WorldFactory.CreateText(_guest.transform, "GuestBadge", "", 2.6f, new Vector3(-0.35f, 0.78f, -0.3f), new Vector2(0.8f, 0.4f));
        _guestBadge.fontStyle = FontStyles.Bold;
        _guest.SetActive(false);

        _starLabel = WorldFactory.CreateText(transform, "StarLabel", "", 2.6f, new Vector3(0.42f, 0.66f, -DEPTH / 2f - 0.1f), new Vector2(1.1f, 0.5f));
        _starLabel.fontStyle = FontStyles.Bold;
        _starLabel.textWrappingMode = TextWrappingModes.NoWrap;

        _starRow = new GameObject("StarRow").transform;
        _starRow.SetParent(transform, false);
        _starRow.localPosition = new Vector3(0.38f, 0.38f, -DEPTH / 2f - 0.1f);
        for (int i = 0; i < MAX_STARS; i++)
        {
            GameObject star = new GameObject($"Star{i + 1}");
            star.transform.SetParent(_starRow, false);
            star.transform.localPosition = new Vector3((i - 1) * STAR_SIZE * 1.05f, 0f, 0f);
            star.transform.localScale = Vector3.one * STAR_SIZE;
            SpriteRenderer renderer = star.AddComponent<SpriteRenderer>();
            renderer.sprite = starSprite;
            _stars.Add(renderer);
        }

        _starRow.gameObject.SetActive(false);
    }

    public void SetRoomIndex(int roomIndex)
    {
        RoomIndex = roomIndex;
        OccupantIndex = -1;
        _guest.SetActive(false);
        _starLabel.text = "";
        _starRow.gameObject.SetActive(false);
        SetLight(IsOpen ? OPEN_COLOR : CLOSED_COLOR);
    }

    public void SetOccupant(int guestIndex, string badge)
    {
        OccupantIndex = guestIndex;
        _guest.SetActive(guestIndex >= 0);
        _guestBadge.text = badge;
    }

    public void SetStars(int count, bool isVisible)
    {
        _starRow.gameObject.SetActive(isVisible);
        bool isScared = isVisible && count == 0;
        _starLabel.text = isScared ? "Scared!" : "";
        _starLabel.color = STAR_SCARED_COLOR;
        for (int i = 0; i < _stars.Count; i++)
        {
            _stars[i].color = i < count ? STAR_ON_COLOR : STAR_OFF_COLOR;
        }
    }

    public void SetPreviewScale(bool isPreview)
    {
        _starRow.localScale = isPreview ? Vector3.one * 1.3f : Vector3.one;
    }

    public void RefreshPlate(Plate current, Plate initial, IReadOnlyList<ECellMark> marks, bool hasViolation, bool isFirstLocked)
    {
        _plate.Refresh(current, initial, marks, hasViolation, isFirstLocked);
    }

    public void SetNightMode(bool isNight)
    {
        if (isNight)
        {
            SetLight(DARK_COLOR);
            _starLabel.text = "";
            _starRow.gameObject.SetActive(false);
            return;
        }

        SetLight(IsOpen ? OPEN_COLOR : CLOSED_COLOR);
    }

    public void SetResult(EStayResult result)
    {
        switch (result)
        {
            case EStayResult.Jackpot:
                SetLight(JACKPOT_COLOR);
                break;
            case EStayResult.Lucky:
                SetLight(LUCKY_COLOR);
                break;
            case EStayResult.Calm:
                SetLight(CALM_COLOR);
                break;
            default:
                SetLight(SCARED_COLOR);
                break;
        }

        SetStars(GuestScorer.GetStars(result), true);
        _starLabel.text = result.ToString();
        _starLabel.color = Color.white;
    }

    private void SetLight(Color color)
    {
        WorldFactory.SetColor(_backWall, color);
    }
}
