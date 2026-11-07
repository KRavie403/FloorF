using System.Collections.Generic;
using UnityEngine;

public class HotelView : MonoBehaviour
{
    private const float ROOM_WIDTH = 2f;
    private const float FLOOR_HEIGHT = 1.5f;
    private const float ELEVATOR_WIDTH = 1.3f;
    private const float CAMERA_FOV = 22f;
    private const float CAMERA_DISTANCE = 27f;
    private const float CAMERA_HEIGHT = 4.2f;
    private const float CAMERA_LOOK_HEIGHT = 2.6f;

    private static readonly Color SLAB_COLOR = new Color(0.36f, 0.3f, 0.27f);
    private static readonly Color ELEVATOR_COLOR = new Color(0.6f, 0.52f, 0.36f);
    private static readonly Color ROOF_COLOR = new Color(0.42f, 0.16f, 0.14f);

    [Header("Hierarchy")]
    [SerializeField]
    private Camera _mainCamera;

    [Header("Project")]
    [SerializeField]
    private Sprite _starSprite;

    private readonly List<RoomView> _rooms = new List<RoomView>();
    private readonly List<ECellMark> _marks = new List<ECellMark>();
    private readonly HashSet<int> _violationRooms = new HashSet<int>();
    private int _previewGuest = -1;
    private RoomView _previewRoom;

    public Camera MainCamera => _mainCamera;

    private void Awake()
    {
        InitCamera();
        InitBuilding();
    }

    private void OnEnable()
    {
        GameFlow.Instance.OnNightStarted += RefreshRoomIndexes;
        GameFlow.Instance.OnHotelChanged += RefreshRooms;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void SetPreview(int guestIndex, RoomView room)
    {
        if (_previewGuest == guestIndex && _previewRoom == room)
        {
            return;
        }

        _previewGuest = guestIndex;
        _previewRoom = room;
        RefreshRooms();
    }

    public void SetNightMode(bool isNight)
    {
        foreach (RoomView room in _rooms)
        {
            room.SetNightMode(isNight);
        }
    }

    public void ShowStayResult(GuestStay stay)
    {
        foreach (RoomView room in _rooms)
        {
            if (room.RoomIndex == stay.RoomIndex)
            {
                room.SetResult(stay.Result);
                return;
            }
        }
    }

    private void InitCamera()
    {
        float centerY = HotelConstants.FLOOR_COUNT * FLOOR_HEIGHT / 2f;
        _mainCamera.orthographic = false;
        _mainCamera.fieldOfView = CAMERA_FOV;
        _mainCamera.transform.position = new Vector3(0f, centerY + CAMERA_HEIGHT - CAMERA_LOOK_HEIGHT, -CAMERA_DISTANCE);
        _mainCamera.transform.LookAt(new Vector3(0f, centerY, 0f));
    }

    private void InitBuilding()
    {
        float hotelWidth = HotelConstants.ROOMS_PER_FLOOR * ROOM_WIDTH;
        float hotelHeight = HotelConstants.FLOOR_COUNT * FLOOR_HEIGHT;
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            float y = (floor - 1) * FLOOR_HEIGHT;
            WorldFactory.CreateBlock(transform, $"FloorSlab{floor}", PrimitiveType.Cube, new Vector3(-ELEVATOR_WIDTH / 2f, y, 0f), new Vector3(hotelWidth + ELEVATOR_WIDTH, 0.1f, 1.1f), SLAB_COLOR, false);
            for (int door = 1; door <= HotelConstants.ROOMS_PER_FLOOR; door++)
            {
                GameObject roomObject = new GameObject($"Room_{floor}0{door}");
                roomObject.transform.SetParent(transform, false);
                roomObject.transform.localPosition = new Vector3((door - 2.5f) * ROOM_WIDTH, y + 0.05f, 0f);
                RoomView room = roomObject.AddComponent<RoomView>();
                room.Init(floor, door, _starSprite != null ? _starSprite : TempStarSprite.Get());
                _rooms.Add(room);
            }
        }

        float elevatorX = -hotelWidth / 2f - ELEVATOR_WIDTH / 2f;
        WorldFactory.CreateBlock(transform, "ElevatorShaft", PrimitiveType.Cube, new Vector3(elevatorX, hotelHeight / 2f, 0.2f), new Vector3(ELEVATOR_WIDTH - 0.1f, hotelHeight, 0.8f), ELEVATOR_COLOR, false);
        WorldFactory.CreateBlock(transform, "Roof", PrimitiveType.Cube, new Vector3(-ELEVATOR_WIDTH / 2f, hotelHeight + 0.3f, 0f), new Vector3(hotelWidth + ELEVATOR_WIDTH + 0.4f, 0.5f, 1.3f), ROOF_COLOR, false);
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            string label = floor == HotelConstants.FLOOR_COUNT ? "F" : floor.ToString();
            Vector3 position = new Vector3(elevatorX, (floor - 0.5f) * FLOOR_HEIGHT, -0.25f);
            WorldFactory.CreateText(transform, $"ElevatorButton{floor}", label, 6f, position, new Vector2(1f, 1f));
        }
    }

    private void RefreshRoomIndexes()
    {
        IReadOnlyList<Room> stateRooms = GameFlow.Instance.State.Rooms;
        foreach (RoomView view in _rooms)
        {
            int index = -1;
            for (int i = 0; i < stateRooms.Count; i++)
            {
                if (stateRooms[i].Floor == view.Floor && stateRooms[i].Door == view.Door)
                {
                    index = i;
                    break;
                }
            }

            view.SetRoomIndex(index);
        }

        _previewGuest = -1;
        _previewRoom = null;
    }

    private void RefreshRooms()
    {
        GameFlow flow = GameFlow.Instance;
        HotelState state = flow.State;
        _violationRooms.Clear();
        foreach (SuspicionViolation violation in SuspicionEvaluator.Evaluate(state).Violations)
        {
            _violationRooms.Add(violation.RoomIndex);
        }

        foreach (RoomView view in _rooms)
        {
            if (!view.IsOpen)
            {
                RefreshClosedRoom(view);
                continue;
            }

            Room room = state.Rooms[view.RoomIndex];
            int occupant = FindOccupant(state, view.RoomIndex);
            view.SetOccupant(occupant, occupant >= 0 ? GuestLabels.GetBadge(state.Night.Guests[occupant]) : "");

            bool isPreview = _previewGuest >= 0 && view == _previewRoom;
            int reader = isPreview ? _previewGuest : occupant;
            FillMarks(state, reader, room.CurrentPlate);
            view.RefreshPlate(room.CurrentPlate, room.InitialPlate, _marks, _violationRooms.Contains(view.RoomIndex), room.IsFirstCharLocked);

            view.SetPreviewScale(isPreview);
            if (reader < 0)
            {
                view.SetStars(0, false);
                continue;
            }

            view.SetStars(flow.GetPreviewStars(reader, view.RoomIndex), true);
        }
    }

    private void RefreshClosedRoom(RoomView view)
    {
        view.SetOccupant(-1, "");
        int floor = view.Floor;
        Room preview = new Room(floor, view.Door, false);
        FillMarks(GameFlow.Instance.State, -1, preview.InitialPlate);
        view.RefreshPlate(preview.InitialPlate, preview.InitialPlate, _marks, false, false);
    }

    private void FillMarks(HotelState state, int guestIndex, Plate plate)
    {
        _marks.Clear();
        for (int i = 0; i < Plate.LENGTH; i++)
        {
            _marks.Add(guestIndex >= 0 ? GuestScorer.GetCellMark(state.Night.Guests[guestIndex], plate, i) : ECellMark.None);
        }
    }

    private static int FindOccupant(HotelState state, int roomIndex)
    {
        IReadOnlyList<int> guestRooms = state.GuestRooms;
        for (int i = 0; i < guestRooms.Count; i++)
        {
            if (guestRooms[i] == roomIndex)
            {
                return i;
            }
        }

        return -1;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnNightStarted -= RefreshRoomIndexes;
        GameFlow.Instance.OnHotelChanged -= RefreshRooms;
    }
}
