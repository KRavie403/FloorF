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
    private const int ABANDONED_BELIEF = 2;
    private const float ELEVATOR_DOOR_HEIGHT = 0.95f;
    private const float ELEVATOR_LABEL_HEIGHT = 1.22f;
    private const float EXTERIOR_YAW = 180f;
    private const float ROOF_HEIGHT = 1.5f;
    private const float ROOF_DEPTH = 1.2f;
    private const float ROOF_OVERHANG = 0.4f;
    private const float PILLAR_GAP = 0.1f;
    private const float OUTER_WALL_WIDTH = 0.22f;
    private const float PILLAR_WIDTH = 0.32f;
    private const float PILLAR_DEPTH = 0.3f;
    private const float PILLAR_Z = -0.42f;
    private const float FACADE_LIGHT_DISTANCE = 9f;
    private const float FACADE_LIGHT_HEIGHT = 4f;
    private const float FACADE_LIGHT_ANGLE = 100f;
    private const float FACADE_LIGHT_RANGE = 22f;
    private const float FACADE_LIGHT_INTENSITY = 45f;
    private const float FACADE_NIGHT_RATIO = 0.35f;
    private const float ELEVATOR_SPOT_HEIGHT = 1.45f;
    private const float ELEVATOR_SPOT_Z = -1.35f;
    private const float ELEVATOR_SPOT_ANGLE = 50f;
    private const float ELEVATOR_SPOT_RANGE = 4f;
    private const float ELEVATOR_SPOT_INTENSITY = 30f;
    private const float ELEVATOR_SPOT_TILT = 55f;
    private const float ELEVATOR_SPOT_IN_SECONDS = 0.15f;
    private const float ELEVATOR_SPOT_HOLD_SECONDS = 0.6f;
    private const float ELEVATOR_SPOT_OUT_SECONDS = 0.5f;
    private const float FOUR_SPOT_Z = -0.7f;
    private const float SIDE_TABLE_OFFSET = 0.47f;
    private const float SIDE_TABLE_Z = -0.42f;
    private const float SIDE_TABLE_HEIGHT = 0.34f;
    private const float SIDE_VASE_HEIGHT = 0.24f;
    private const float CLOVER_HEIGHT = 0.25f;
    private const float CLOVER_POT_HEIGHT = 0.14f;
    private const float CLOVER_SOIL_RATIO = 0.85f;
    private const int CLOVER_STAGE_BELIEF = 3;
    private const float CLOVER_PUNCH = 0.25f;
    private const float CLOVER_PUNCH_SECONDS = 0.6f;
    private const float FOUR_SPOT_TILT = 72f;
    private const float FOUR_SPOT_START_ANGLE = 8f;
    private const float FOUR_SPOT_ANGLE = 60f;
    private const float FOUR_SPOT_INTENSITY = 45f;
    private const float FOUR_SPOT_IN_SECONDS = 0.25f;
    private const float FOUR_SPOT_HOLD_SECONDS = 3f;
    private const float FOUR_SPOT_OUT_SECONDS = 1.5f;
    private static readonly Vector3 ROOF_ROTATION = new Vector3(-90f, 0f, 0f);

    private static readonly Color OUTER_WALL_COLOR = new Color(0.82f, 0.74f, 0.6f);
    // Plant heights for the sprout, two leaves and three leaves that grow out of the F floor pot.
    private static readonly List<float> CLOVER_PLANT_HEIGHTS = new List<float> { 0.12f, 0.14f, 0.17f };
    private static readonly Color SLAB_COLOR = new Color(0.36f, 0.3f, 0.27f);
    private static readonly Color ELEVATOR_COLOR = new Color(0.6f, 0.52f, 0.36f);
    private static readonly Color ROOF_COLOR = new Color(0.42f, 0.16f, 0.14f);
    private static readonly Color FACADE_LIGHT_COLOR = new Color(1f, 0.93f, 0.8f);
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
    private readonly List<GameObject> _cloverStages = new List<GameObject>();
    private GameObject _cloverPot;
    private Transform _floorClover;
    private Tween _cloverTween;
    private int _cloverStage = -1;
    private int _previewGuest = -1;
    private RoomView _previewRoom;
    private int _unscrewRoom = NO_ROOM;
    private int _changedRoom = NO_ROOM;
    private readonly Dictionary<int, int> _shownStars = new Dictionary<int, int>();
    private CancellationToken _destroyToken;
    private Vector3 _cameraHome;
    private NightBackdrop _backdrop;
    private Tween _cameraTween;
    private Light _facadeLight;
    private Light _elevatorSpot;
    private Tween _spotTween;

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
        GameFlow.Instance.OnCheckedIn += FlashElevator;
        GameFlow.Instance.OnDigitChanged += MarkDigitChanged;
        GameFlow.Instance.OnNearMiss += ShowNearMiss;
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
        _spotTween?.Kill();
        _cloverTween?.Kill();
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
        if (_facadeLight != null)
        {
            _facadeLight.intensity = isNight ? FACADE_LIGHT_INTENSITY * FACADE_NIGHT_RATIO : FACADE_LIGHT_INTENSITY;
        }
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

        WorldFactory.CreateBlock(transform, "TopSlab", PrimitiveType.Cube, new Vector3(-ELEVATOR_WIDTH / 2f, hotelHeight, 0f), new Vector3(hotelWidth + ELEVATOR_WIDTH, 0.1f, 1f), SLAB_COLOR, false);
        float elevatorX = GetElevatorX();
        WorldFactory.CreateBlock(transform, "ElevatorShaft", PrimitiveType.Cube, new Vector3(elevatorX, hotelHeight / 2f, 0.2f), new Vector3(ELEVATOR_WIDTH - 0.1f, hotelHeight, 0.8f), ELEVATOR_COLOR, false);
        InitRoof(hotelWidth, hotelHeight);
        InitPillars(hotelWidth);
        InitOuterWalls(hotelWidth, hotelHeight);
        InitFacadeLight(hotelHeight);
        InitElevatorSpot();
        InitSideTables();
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

    private void InitOuterWalls(float hotelWidth, float hotelHeight)
    {
        float leftX = GetElevatorX() - ELEVATOR_WIDTH / 2f;
        float rightX = hotelWidth / 2f;
        Vector3 size = new Vector3(OUTER_WALL_WIDTH, hotelHeight + 0.2f, 1f);
        WorldFactory.CreateBlock(transform, "OuterWallLeft", PrimitiveType.Cube, new Vector3(leftX - OUTER_WALL_WIDTH / 2f, size.y / 2f, 0f), size, OUTER_WALL_COLOR, false);
        WorldFactory.CreateBlock(transform, "OuterWallRight", PrimitiveType.Cube, new Vector3(rightX + OUTER_WALL_WIDTH / 2f, size.y / 2f, 0f), size, OUTER_WALL_COLOR, false);
    }

    private void InitPillars(float hotelWidth)
    {
        if (_exteriorModels.Pillar == null)
        {
            return;
        }

        float leftX = GetElevatorX() - ELEVATOR_WIDTH / 2f - PILLAR_GAP;
        float rightX = hotelWidth / 2f + PILLAR_GAP;
        Vector3 size = new Vector3(PILLAR_WIDTH, FLOOR_HEIGHT, PILLAR_DEPTH);
        Vector3 rotation = _exteriorModels.Pillar.transform.localEulerAngles;
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            float y = (floor - 1) * FLOOR_HEIGHT;
            WorldFactory.CreateModelFitted(transform, $"PillarLeft{floor}", _exteriorModels.Pillar, new Vector3(leftX, y, PILLAR_Z), size, rotation);
            WorldFactory.CreateModelFitted(transform, $"PillarRight{floor}", _exteriorModels.Pillar, new Vector3(rightX, y, PILLAR_Z), size, rotation);
        }
    }

    private void InitFacadeLight(float hotelHeight)
    {
        Vector3 target = new Vector3(-ELEVATOR_WIDTH / 2f, hotelHeight / 2f, 0f);
        GameObject lightObject = new GameObject("FacadeLight");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localPosition = target + new Vector3(0f, FACADE_LIGHT_HEIGHT, -FACADE_LIGHT_DISTANCE);
        lightObject.transform.LookAt(transform.TransformPoint(target));
        _facadeLight = lightObject.AddComponent<Light>();
        _facadeLight.type = LightType.Spot;
        _facadeLight.spotAngle = FACADE_LIGHT_ANGLE;
        _facadeLight.innerSpotAngle = FACADE_LIGHT_ANGLE * 0.6f;
        _facadeLight.range = FACADE_LIGHT_RANGE;
        _facadeLight.intensity = FACADE_LIGHT_INTENSITY;
        _facadeLight.color = FACADE_LIGHT_COLOR;
        _facadeLight.shadows = LightShadows.None;
    }

    private void InitElevatorSpot()
    {
        GameObject lightObject = new GameObject("ElevatorSpot");
        lightObject.transform.SetParent(transform, false);
        lightObject.transform.localRotation = Quaternion.Euler(ELEVATOR_SPOT_TILT, 0f, 0f);
        _elevatorSpot = lightObject.AddComponent<Light>();
        _elevatorSpot.type = LightType.Spot;
        _elevatorSpot.spotAngle = ELEVATOR_SPOT_ANGLE;
        _elevatorSpot.innerSpotAngle = ELEVATOR_SPOT_ANGLE * 0.5f;
        _elevatorSpot.range = ELEVATOR_SPOT_RANGE;
        _elevatorSpot.intensity = 0f;
        _elevatorSpot.color = FACADE_LIGHT_COLOR;
        _elevatorSpot.shadows = LightShadows.None;
        _elevatorSpot.enabled = false;
    }

    private void InitSideTables()
    {
        float x = GetElevatorX() + SIDE_TABLE_OFFSET;
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            float floorY = (floor - 1) * FLOOR_HEIGHT + 0.05f;
            if (_roomProps.Nightstand != null)
            {
                WorldFactory.CreateModel(transform, $"ElevatorTable{floor}", _roomProps.Nightstand, new Vector3(x, floorY, SIDE_TABLE_Z), SIDE_TABLE_HEIGHT, EXTERIOR_YAW);
            }

            Vector3 top = new Vector3(x, floorY + SIDE_TABLE_HEIGHT, SIDE_TABLE_Z);
            if (floor != HotelConstants.FLOOR_COUNT)
            {
                if (_roomProps.Vase != null)
                {
                    WorldFactory.CreateModel(transform, $"ElevatorVase{floor}", _roomProps.Vase, top, SIDE_VASE_HEIGHT, EXTERIOR_YAW);
                }

                continue;
            }

            InitFloorClover(top);
        }
    }

    private void InitFloorClover(Vector3 top)
    {
        _floorClover = new GameObject("FloorClover").transform;
        _floorClover.SetParent(transform, false);
        _floorClover.localPosition = top;
        if (_exteriorModels.CloverPot != null)
        {
            _cloverPot = WorldFactory.CreateModel(_floorClover, "CloverPot", _exteriorModels.CloverPot, Vector3.zero, CLOVER_POT_HEIGHT, EXTERIOR_YAW).gameObject;
            List<GameObject> plants = new List<GameObject> { _exteriorModels.CloverSprout, _exteriorModels.CloverTwoLeaves, _exteriorModels.CloverThreeLeaves };
            for (int i = 0; i < plants.Count; i++)
            {
                if (plants[i] == null)
                {
                    continue;
                }

                Transform soil = new GameObject($"CloverPlant{i + 1}").transform;
                soil.SetParent(_floorClover, false);
                soil.localPosition = new Vector3(0f, CLOVER_POT_HEIGHT * CLOVER_SOIL_RATIO, 0f);
                WorldFactory.CreateModel(soil, plants[i].name, plants[i], Vector3.zero, CLOVER_PLANT_HEIGHTS[i], EXTERIOR_YAW);
                _cloverStages.Add(soil.gameObject);
            }
        }

        if (_exteriorModels.Clover != null)
        {
            Transform full = new GameObject("CloverFull").transform;
            full.SetParent(_floorClover, false);
            WorldFactory.CreateModel(full, _exteriorModels.Clover.name, _exteriorModels.Clover, Vector3.zero, CLOVER_HEIGHT, EXTERIOR_YAW);
            _cloverStages.Add(full.gameObject);
        }
    }

    private void RefreshClover()
    {
        if (_cloverStages.Count == 0)
        {
            return;
        }

        int last = _cloverStages.Count - 1;
        int stage = Mathf.Clamp(GameFlow.Instance.Belief / CLOVER_STAGE_BELIEF, 0, last);
        if (stage == _cloverStage)
        {
            return;
        }

        bool isGrowing = _cloverStage >= 0 && stage > _cloverStage;
        _cloverStage = stage;
        for (int i = 0; i <= last; i++)
        {
            _cloverStages[i].SetActive(i == stage);
        }

        bool isFullClover = stage == last && _exteriorModels.Clover != null;
        if (_cloverPot != null)
        {
            _cloverPot.SetActive(!isFullClover);
        }

        _cloverTween?.Kill();
        Transform grown = _cloverStages[stage].transform;
        grown.localScale = Vector3.one;
        if (isGrowing)
        {
            _cloverTween = grown.DOPunchScale(Vector3.one * CLOVER_PUNCH, CLOVER_PUNCH_SECONDS, 5);
        }
    }

    public void ShineFourSpot()
    {
        float floorY = (HotelConstants.FLOOR_COUNT - 1) * FLOOR_HEIGHT;
        Transform spot = _elevatorSpot.transform;
        spot.localPosition = new Vector3(GetElevatorX(), floorY + ELEVATOR_SPOT_HEIGHT, FOUR_SPOT_Z);
        spot.localRotation = Quaternion.Euler(FOUR_SPOT_TILT, 0f, 0f);
        _elevatorSpot.enabled = true;
        _elevatorSpot.intensity = 0f;
        _elevatorSpot.spotAngle = FOUR_SPOT_START_ANGLE;
        _spotTween?.Kill();
        _spotTween = DOTween.Sequence()
            .Append(DOTween.To(() => _elevatorSpot.intensity, value => _elevatorSpot.intensity = value, FOUR_SPOT_INTENSITY, FOUR_SPOT_IN_SECONDS))
            .Join(DOTween.To(() => _elevatorSpot.spotAngle, value => _elevatorSpot.spotAngle = value, FOUR_SPOT_ANGLE, FOUR_SPOT_IN_SECONDS).SetEase(Ease.OutQuad))
            .AppendInterval(FOUR_SPOT_HOLD_SECONDS)
            .Append(DOTween.To(() => _elevatorSpot.intensity, value => _elevatorSpot.intensity = value, 0f, FOUR_SPOT_OUT_SECONDS))
            .OnComplete(ResetElevatorSpot);
    }

    private void ResetElevatorSpot()
    {
        _elevatorSpot.enabled = false;
        _elevatorSpot.spotAngle = ELEVATOR_SPOT_ANGLE;
        _elevatorSpot.transform.localRotation = Quaternion.Euler(ELEVATOR_SPOT_TILT, 0f, 0f);
    }

    private void FlashElevator(int roomIndex)
    {
        RoomView room = _rooms.Find(view => view.RoomIndex == roomIndex);
        if (room == null)
        {
            return;
        }

        float floorY = (room.Floor - 1) * FLOOR_HEIGHT;
        _spotTween?.Kill();
        ResetElevatorSpot();
        _elevatorSpot.transform.localPosition = new Vector3(GetElevatorX(), floorY + ELEVATOR_SPOT_HEIGHT, ELEVATOR_SPOT_Z);
        _elevatorSpot.enabled = true;
        _elevatorSpot.intensity = 0f;
        _spotTween = DOTween.Sequence()
            .Append(DOTween.To(() => _elevatorSpot.intensity, value => _elevatorSpot.intensity = value, ELEVATOR_SPOT_INTENSITY, ELEVATOR_SPOT_IN_SECONDS))
            .AppendInterval(ELEVATOR_SPOT_HOLD_SECONDS)
            .Append(DOTween.To(() => _elevatorSpot.intensity, value => _elevatorSpot.intensity = value, 0f, ELEVATOR_SPOT_OUT_SECONDS))
            .OnComplete(() => _elevatorSpot.enabled = false);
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
                previous.SetUnscrew(-1f, false);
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
            room.SetUnscrew(flow.UnscrewProgress, flow.IsUnscrewHeld);
        }
    }

    private void ShowNearMiss(int roomIndex)
    {
        RoomView room = FindRoomView(roomIndex);
        if (room != null)
        {
            room.PlayCloseCall(Localization.Get("message.close_call"));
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
        RefreshClover();
        _shownStars.Clear();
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
            bool isFloorF = view.Floor == HotelConstants.FLOOR_COUNT;
            int belief = GameFlow.Instance.Belief;
            view.SetFloorMood(isFloorF && belief >= LOVED_BELIEF, isFloorF && belief <= ABANDONED_BELIEF);
            view.SetUnscrew(-1f, false);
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
            view.SetOccupant(occupant, guest, guest is null ? null : _guestModels.Get(guest, occupant), guest is null ? null : _guestModels.GetMaterial(guest, occupant));

            bool isPreview = _previewGuest >= 0 && view == _previewRoom;
            int reader = isPreview ? _previewGuest : occupant;
            FillMarks(state, reader, room.CurrentPlate);
            view.RefreshPlate(room.CurrentPlate, room.InitialPlate, _marks, room.IsFirstCharLocked);

            view.SetPreviewScale(isPreview);
            if (reader < 0)
            {
                view.SetStars(0, false);
                view.SetScared(false);
                continue;
            }

            int stars = flow.GetPreviewStars(reader, view.RoomIndex);
            view.SetStars(stars, true);
            view.SetScared(!isPreview && stars == 0);
            if (isPreview)
            {
                continue;
            }

            if (view.RoomIndex == _changedRoom && _shownStars.TryGetValue(view.RoomIndex, out int previous))
            {
                view.PlayStarReaction(stars - previous);
            }

            _shownStars[view.RoomIndex] = stars;
        }

        _changedRoom = NO_ROOM;
    }

    private void MarkDigitChanged(int roomIndex, int position, char digit)
    {
        _changedRoom = roomIndex;
    }

    private void RefreshClosedRoom(RoomView view)
    {
        view.SetOccupant(-1, null, null, null);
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
        GameFlow.Instance.OnCheckedIn -= FlashElevator;
        GameFlow.Instance.OnDigitChanged -= MarkDigitChanged;
        GameFlow.Instance.OnNearMiss -= ShowNearMiss;
    }
}
