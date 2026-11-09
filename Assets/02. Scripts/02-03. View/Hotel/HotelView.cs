using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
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
    private const float CAUGHT_SECONDS = 1.2f;
    private const float INTRO_CAMERA_DISTANCE = 14f;
    private const float INTRO_CAMERA_SECONDS = 1.8f;
    private const int NO_ROOM = -1;
    private const int LOVED_BELIEF = 6;
    private const float ELEVATOR_DOOR_HEIGHT = 0.95f;
    private const float ELEVATOR_LABEL_HEIGHT = 1.22f;
    private const float EXTERIOR_YAW = 180f;
    private const float ROOF_HEIGHT = 1.5f;
    private const float ROOF_DEPTH = 1.2f;
    private const float ROOF_OVERHANG = 0.4f;
    private const float PILLAR_GAP = 0.12f;
    private const float PILLAR_Z = -0.42f;
    private static readonly Vector3 ROOF_ROTATION = new Vector3(-90f, 0f, 0f);

    private static readonly Color SLAB_COLOR = new Color(0.36f, 0.3f, 0.27f);
    private static readonly Color ELEVATOR_COLOR = new Color(0.6f, 0.52f, 0.36f);
    private static readonly Color ROOF_COLOR = new Color(0.42f, 0.16f, 0.14f);
    private static readonly Color BUTTON_COLOR = Color.white;
    private static readonly Color WATCHED_COLOR = new Color(1f, 0.3f, 0.25f);

    [Header("Hierarchy")]
    [SerializeField]
    private Camera _mainCamera;

    [Header("Project")]
    [SerializeField]
    private Sprite _starSprite;

    [Header("Project - Models")]
    [SerializeField]
    private GameObject _doorFrameModel;

    [SerializeField]
    private GameObject _doorPanelModel;

    [Header("Project - Materials")]
    [SerializeField]
    private Material _blockMaterial;

    [SerializeField]
    private TMP_FontAsset _digitFont;

    [Header("Project - Guests")]
    [SerializeField]
    private GuestModels _guestModels = new GuestModels();

    [Header("Project - Rooms")]
    [SerializeField]
    private RoomProps _roomProps = new RoomProps();

    [Header("Project - Exterior")]
    [SerializeField]
    private ExteriorModels _exteriorModels = new ExteriorModels();

    [Header("Project - Backdrop")]
    [SerializeField]
    private BackdropModels _backdropModels = new BackdropModels();

    private readonly List<RoomView> _rooms = new List<RoomView>();
    private readonly List<ECellMark> _marks = new List<ECellMark>();
    private readonly List<TextMeshPro> _elevatorButtons = new List<TextMeshPro>();
    private int _previewGuest = -1;
    private RoomView _previewRoom;
    private int _unscrewRoom = NO_ROOM;
    private CancellationToken _destroyToken;
    private Vector3 _cameraHome;
    private NightBackdrop _backdrop;
    private Tween _cameraTween;

    public Camera MainCamera => _mainCamera;

    private void Awake()
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();
        WorldFactory.Init(_blockMaterial, _digitFont);
        InitCamera();
        InitBuilding();
        _backdrop = gameObject.AddComponent<NightBackdrop>();
        _backdrop.Init(_mainCamera, HotelConstants.FLOOR_COUNT * FLOOR_HEIGHT / 2f, _backdropModels);
    }

    private void OnEnable()
    {
        GameFlow.Instance.OnNightStarted += RefreshRoomIndexes;
        GameFlow.Instance.OnHotelChanged += RefreshRooms;
        GameFlow.Instance.OnCaught += ShowCaught;
    }

    private void LateUpdate()
    {
        if (!GameFlow.HasInstance)
        {
            return;
        }

        GameFlow flow = GameFlow.Instance;
        if (!flow.IsPlanning || ReferenceEquals(flow.Watch, null))
        {
            return;
        }

        RefreshLights(flow);
        RefreshUnscrew(flow);
    }

    private void OnDisable()
    {
        _cameraTween?.Kill();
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
        PlayPreviewMatch();
    }

    public void PlayIntroCamera()
    {
        Transform cameraTransform = _mainCamera.transform;
        cameraTransform.position = _cameraHome + cameraTransform.forward * INTRO_CAMERA_DISTANCE;
        _cameraTween?.Kill();
        _cameraTween = cameraTransform.DOMove(_cameraHome, INTRO_CAMERA_SECONDS).SetEase(Ease.InOutSine);
    }

    public Transform GetElevatorButton(int floor)
    {
        return _elevatorButtons[floor - 1].transform;
    }

    public void SetElevatorLabel(int floor, string label)
    {
        _elevatorButtons[floor - 1].text = label;
    }

    public void SetElevatorColor(int floor, Color color)
    {
        _elevatorButtons[floor - 1].color = color;
    }

    public void CelebrateFloor(int floor)
    {
        foreach (RoomView room in _rooms)
        {
            if (room.Floor == floor)
            {
                room.SetCelebrate();
            }
        }
    }

    public void FocusCamera(Transform target, float distance, float seconds)
    {
        Transform cameraTransform = _mainCamera.transform;
        _cameraTween?.Kill();
        _cameraTween = cameraTransform.DOMove(target.position - cameraTransform.forward * distance, seconds).SetEase(Ease.InOutSine);
    }

    public void ResetCamera(float seconds)
    {
        _cameraTween?.Kill();
        if (seconds <= 0f)
        {
            _mainCamera.transform.position = _cameraHome;
            return;
        }

        _cameraTween = _mainCamera.transform.DOMove(_cameraHome, seconds).SetEase(Ease.InOutSine);
    }

    public void SetNightMode(bool isNight)
    {
        _backdrop.SetNightMode(isNight);
        foreach (RoomView room in _rooms)
        {
            room.SetNightMode(isNight);
        }
    }

    public void ShowStayResult(GuestStay stay)
    {
        RoomView room = FindRoomView(stay.RoomIndex);
        if (room != null)
        {
            room.SetResult(stay.Result);
        }
    }

    private void InitCamera()
    {
        float centerY = HotelConstants.FLOOR_COUNT * FLOOR_HEIGHT / 2f;
        _mainCamera.orthographic = false;
        _mainCamera.fieldOfView = CAMERA_FOV;
        _mainCamera.transform.position = new Vector3(0f, centerY + CAMERA_HEIGHT - CAMERA_LOOK_HEIGHT, -CAMERA_DISTANCE);
        _mainCamera.transform.LookAt(new Vector3(0f, centerY, 0f));
        _cameraHome = _mainCamera.transform.position;
    }

    private void InitBuilding()
    {
        float hotelWidth = HotelConstants.ROOMS_PER_FLOOR * ROOM_WIDTH;
        float hotelHeight = HotelConstants.FLOOR_COUNT * FLOOR_HEIGHT;
        Sprite star = _starSprite != null ? _starSprite : TempStarSprite.Get();
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            float y = (floor - 1) * FLOOR_HEIGHT;
            WorldFactory.CreateBlock(transform, $"FloorSlab{floor}", PrimitiveType.Cube, new Vector3(-ELEVATOR_WIDTH / 2f, y, 0f), new Vector3(hotelWidth + ELEVATOR_WIDTH, 0.1f, 1f), SLAB_COLOR, false);
            for (int door = 1; door <= HotelConstants.ROOMS_PER_FLOOR; door++)
            {
                GameObject roomObject = new GameObject($"Room_{floor}0{door}");
                roomObject.transform.SetParent(transform, false);
                roomObject.transform.localPosition = new Vector3((door - 2.5f) * ROOM_WIDTH, y + 0.05f, 0f);
                RoomView room = roomObject.AddComponent<RoomView>();
                room.Init(floor, door, GetElevatorX() - roomObject.transform.localPosition.x, star, _doorFrameModel, _doorPanelModel, _guestModels.Controller, _roomProps);
                _rooms.Add(room);
            }
        }

        float elevatorX = GetElevatorX();
        WorldFactory.CreateBlock(transform, "ElevatorShaft", PrimitiveType.Cube, new Vector3(elevatorX, hotelHeight / 2f, 0.2f), new Vector3(ELEVATOR_WIDTH - 0.1f, hotelHeight, 0.8f), ELEVATOR_COLOR, false);
        InitRoof(hotelWidth, hotelHeight);
        InitPillars(hotelWidth);
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            string label = floor == HotelConstants.FLOOR_COUNT ? "F" : floor.ToString();
            float floorY = (floor - 1) * FLOOR_HEIGHT;
            bool hasDoor = _exteriorModels.ElevatorDoor != null;
            Vector3 position = new Vector3(elevatorX, hasDoor ? floorY + ELEVATOR_LABEL_HEIGHT : floorY + FLOOR_HEIGHT / 2f, -0.25f);
            TextMeshPro elevatorLabel = WorldFactory.CreateText(transform, $"ElevatorButton{floor}", label, hasDoor ? 4f : 6f, position, new Vector2(1f, 1f));
            WorldFactory.SetDigitFont(elevatorLabel);
            _elevatorButtons.Add(elevatorLabel);
            if (hasDoor)
            {
                WorldFactory.CreateModel(transform, $"ElevatorDoor{floor}", _exteriorModels.ElevatorDoor, new Vector3(elevatorX, floorY + 0.05f, -0.22f), ELEVATOR_DOOR_HEIGHT, EXTERIOR_YAW);
            }
        }

    }

    private void InitRoof(float hotelWidth, float hotelHeight)
    {
        float width = hotelWidth + ELEVATOR_WIDTH + 0.4f;
        WorldFactory.CreateBlock(transform, "Roof", PrimitiveType.Cube, new Vector3(-ELEVATOR_WIDTH / 2f, hotelHeight + 0.15f, 0f), new Vector3(width, 0.2f, 1.3f), ROOF_COLOR, false);
        if (_exteriorModels.Roof == null)
        {
            return;
        }

        Vector3 bottom = new Vector3(-ELEVATOR_WIDTH / 2f, hotelHeight + 0.2f, 0f);
        WorldFactory.CreateModelFitted(transform, "RoofModel", _exteriorModels.Roof, bottom, new Vector3(width + ROOF_OVERHANG, ROOF_HEIGHT, ROOF_DEPTH), ROOF_ROTATION);
    }

    private void InitPillars(float hotelWidth)
    {
        if (_exteriorModels.Pillar == null)
        {
            return;
        }

        float leftX = GetElevatorX() - ELEVATOR_WIDTH / 2f - PILLAR_GAP;
        float rightX = hotelWidth / 2f + PILLAR_GAP;
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            float y = (floor - 1) * FLOOR_HEIGHT;
            WorldFactory.CreateModel(transform, $"PillarLeft{floor}", _exteriorModels.Pillar, new Vector3(leftX, y, PILLAR_Z), FLOOR_HEIGHT, 0f);
            WorldFactory.CreateModel(transform, $"PillarRight{floor}", _exteriorModels.Pillar, new Vector3(rightX, y, PILLAR_Z), FLOOR_HEIGHT, 0f);
        }
    }

    private static float GetElevatorX()
    {
        return -HotelConstants.ROOMS_PER_FLOOR * ROOM_WIDTH / 2f - ELEVATOR_WIDTH / 2f;
    }

    private void RefreshLights(GameFlow flow)
    {
        foreach (RoomView room in _rooms)
        {
            if (room.IsOpen)
            {
                room.SetRoomLight(GetLight(flow, room.RoomIndex), Time.deltaTime);
            }
        }

        for (int i = 0; i < _elevatorButtons.Count; i++)
        {
            _elevatorButtons[i].color = flow.Watch.IsFloorWatched(i + 1) ? WATCHED_COLOR : BUTTON_COLOR;
        }
    }

    private static ERoomLight GetLight(GameFlow flow, int roomIndex)
    {
        GuestWatch watch = flow.Watch;
        if (!flow.State.IsOccupied(roomIndex))
        {
            return ERoomLight.Empty;
        }

        if (watch.IsPeeking(roomIndex))
        {
            return ERoomLight.Peeking;
        }

        if (watch.IsWarning(roomIndex))
        {
            return ERoomLight.Warning;
        }

        return watch.IsAwake(roomIndex) ? ERoomLight.Awake : ERoomLight.Asleep;
    }

    private void RefreshUnscrew(GameFlow flow)
    {
        if (_unscrewRoom != flow.UnscrewRoom && _unscrewRoom != NO_ROOM)
        {
            RoomView previous = FindRoomView(_unscrewRoom);
            if (previous != null)
            {
                previous.SetUnscrew(-1f);
            }
        }

        _unscrewRoom = flow.UnscrewRoom;
        if (_unscrewRoom == NO_ROOM)
        {
            return;
        }

        RoomView room = FindRoomView(_unscrewRoom);
        if (room != null)
        {
            room.SetUnscrew(flow.UnscrewProgress);
        }
    }

    private void ShowCaught(int roomIndex)
    {
        RoomView room = FindRoomView(roomIndex);
        if (room != null)
        {
            HideCaughtAsync(room).Forget();
        }
    }

    private async UniTaskVoid HideCaughtAsync(RoomView room)
    {
        room.SetCaught(true);
        room.SetSwearing(true);
        await UniTask.Delay(TimeSpan.FromSeconds(CAUGHT_SECONDS), cancellationToken: _destroyToken);
        room.SetCaught(false);
        room.SetSwearing(false);
    }

    private void PlayPreviewMatch()
    {
        if (_previewGuest < 0 || _previewRoom == null)
        {
            return;
        }

        HotelState state = GameFlow.Instance.State;
        FillMarks(state, _previewGuest, state.Rooms[_previewRoom.RoomIndex].CurrentPlate);
        if (_marks.Contains(ECellMark.Fear))
        {
            AudioDirector.Instance.Play(ESound.FearMatch);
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
            view.SetLoved(view.Floor == HotelConstants.FLOOR_COUNT && GameFlow.Instance.Belief >= LOVED_BELIEF);
            view.SetUnscrew(-1f);
            view.SetCaught(false);
        }

        _previewGuest = -1;
        _previewRoom = null;
        _unscrewRoom = NO_ROOM;
    }

    private void RefreshRooms()
    {
        GameFlow flow = GameFlow.Instance;
        HotelState state = flow.State;
        foreach (RoomView view in _rooms)
        {
            if (!view.IsOpen)
            {
                RefreshClosedRoom(view);
                continue;
            }

            Room room = state.Rooms[view.RoomIndex];
            int occupant = FindOccupant(state, view.RoomIndex);
            GuestDef guest = occupant >= 0 ? state.Night.Guests[occupant] : null;
            view.SetOccupant(occupant, guest is null ? "" : GuestLabels.GetBadge(guest), guest is null ? null : _guestModels.Get(guest, occupant));

            bool isPreview = _previewGuest >= 0 && view == _previewRoom;
            int reader = isPreview ? _previewGuest : occupant;
            FillMarks(state, reader, room.CurrentPlate);
            view.RefreshPlate(room.CurrentPlate, room.InitialPlate, _marks, room.IsFirstCharLocked);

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
        view.SetOccupant(-1, "", null);
        Room preview = new Room(view.Floor, view.Door, false);
        FillMarks(GameFlow.Instance.State, -1, preview.InitialPlate);
        view.RefreshPlate(preview.InitialPlate, preview.InitialPlate, _marks, false);
    }

    private void FillMarks(HotelState state, int guestIndex, Plate plate)
    {
        _marks.Clear();
        for (int i = 0; i < Plate.LENGTH; i++)
        {
            _marks.Add(guestIndex >= 0 ? GuestScorer.GetCellMark(state.Night.Guests[guestIndex], plate, i) : ECellMark.None);
        }
    }

    private RoomView FindRoomView(int roomIndex)
    {
        foreach (RoomView room in _rooms)
        {
            if (room.RoomIndex == roomIndex)
            {
                return room;
            }
        }

        return null;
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
        GameFlow.Instance.OnCaught -= ShowCaught;
    }
}
