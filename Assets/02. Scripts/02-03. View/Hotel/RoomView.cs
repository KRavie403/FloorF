using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class RoomView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private const float WIDTH = 1.9f;
    private const float ROOM_PITCH = 2f;
    private const float DIVIDER_WIDTH = 0.12f;
    private const float HEIGHT = 1.4f;
    private const float DEPTH = 1f;
    private const int MAX_STARS = 3;
    private const float STAR_SIZE = 0.3f;
    private const float FACADE_Z = -0.48f;
    private const float FACADE_THICKNESS = 0.04f;
    private const float DOOR_X = -0.45f;
    private const float DOOR_WIDTH = 0.5f;
    private const float DOOR_HEIGHT = 0.95f;
    private const float DOOR_OPEN_ANGLE = -105f;
    private const float FRAME_MODEL_EXTRA = 0.04f;
    private const float FRAME_MODEL_YAW = 90f;
    private const float DOOR_SPEED = 420f;
    private const float LEAK_WIDTH = 0.5f;
    private const float SQUARE_WIDTH = 0.22f;
    private const float SQUARE_HEIGHT = 0.1f;
    private const float WARNING_LEAK_HEIGHT = 0.16f;
    private const float WARNING_LEAK_ALPHA = 0.7f;
    private const float FAN_WIDTH = 1.4f;
    private const float FAN_HEIGHT = 0.5f;
    private const float OPEN_SPREAD_SECONDS = 0.15f;
    private const float SQUARE_SECONDS = 0.4f;
    private const float REACTION_RISE = 0.35f;
    private const float REACTION_SECONDS = 0.9f;
    private const float REACTION_PUNCH = 0.45f;
    private const float REACTION_VOLUME = 0.4f;
    private const float WARNING_FLICKER_SPEED = 28f;
    private const float SPILL_SECONDS = 0.2f;
    private const float JIGGLE_ANGLE = 4f;
    private const float JIGGLE_SPEED = 50f;
    private const float AWAKE_LEAK_ALPHA = 0.45f;
    private const float GUEST_INSIDE_Z = 0.1f;
    private const float GUEST_OUTSIDE_Z = -0.8f;
    private const float GUEST_SPEED = 3f;
    private const float WALK_SPEED = 4.5f;
    private const float ENTER_SPEED = 2.5f;
    private const float GUEST_HEIGHT = 0.72f;
    private const float DOOR_CREAK_VOLUME = 0.5f;
    private const float FACE_CAMERA_YAW = 180f;
    private const float FACE_RIGHT_YAW = 90f;
    private const float FACE_ROOM_YAW = 0f;

    private const float WALL_GLOW = 0.55f;

    private static readonly Color OPEN_COLOR = new Color(0.82f, 0.79f, 0.72f);
    private static readonly Color CLOSED_COLOR = new Color(0.52f, 0.5f, 0.5f);
    private static readonly Color DARK_COLOR = new Color(0.1f, 0.1f, 0.14f);
    private static readonly Color FACADE_COLOR = new Color(0.72f, 0.6f, 0.46f);
    private static readonly Color FACADE_NIGHT_COLOR = new Color(0.3f, 0.27f, 0.25f);
    private static readonly Color FRAME_COLOR = new Color(0.3f, 0.2f, 0.12f);
    private static readonly Color DOOR_COLOR = new Color(0.48f, 0.3f, 0.18f);
    private static readonly Color LIGHT_ON_COLOR = new Color(1f, 0.85f, 0.45f);
    private static readonly Color LEAK_COLOR = new Color(1f, 0.62f, 0.12f);
    private static readonly Color LIGHT_OFF_COLOR = new Color(0.08f, 0.07f, 0.06f);
    private static readonly Color JACKPOT_COLOR = new Color(1f, 0.82f, 0.25f);
    private static readonly Color LUCKY_COLOR = new Color(1f, 0.68f, 0.42f);
    private static readonly Color CALM_COLOR = new Color(0.78f, 0.8f, 0.82f);
    private static readonly Color SCARED_COLOR = new Color(0.85f, 0.18f, 0.2f);
    private static readonly Color SIDE_COLOR = new Color(0.45f, 0.4f, 0.36f);
    private static readonly Color STAR_ON_COLOR = Color.white;
    private static readonly Color STAR_OFF_COLOR = new Color(0.15f, 0.15f, 0.18f, 0.55f);
    private static readonly Vector3 REACTION_OFFSET = new Vector3(0.48f, 0.02f, -0.02f);
    private static readonly Color REACTION_UP_COLOR = new Color(1f, 0.85f, 0.3f);
    private static readonly Color REACTION_DOWN_COLOR = new Color(1f, 0.35f, 0.3f);
    private static readonly Color ALERT_COLOR = new Color(0.95f, 0.2f, 0.18f);

    private readonly List<SpriteRenderer> _stars = new List<SpriteRenderer>();
    private readonly List<Renderer> _facadePanels = new List<Renderer>();
    private readonly List<Renderer> _sideWalls = new List<Renderer>();
    private Renderer _backWall;
    private PlateView _plate;
    private GameObject _facade;
    private Transform _doorHinge;
    private Renderer _lightStrip;
    private SpriteRenderer _lightLeak;
    private SpriteRenderer _lightFan;
    private Transform _guestRoot;
    private GuestFigure _figure;
    private RoomInterior _interior;
    private bool _isLoved;
    private bool _isAbandoned;
    private RuntimeAnimatorController _guestController;
    private RoomGuestTag _guestTag;
    private bool _hasGuest;
    private TextMeshPro _statusLabel;
    private TextMeshPro _reactionLabel;
    private Sequence _reactionTween;
    private TextMeshPro _swearLabel;
    private Transform _starRow;
    private float _doorAngle;
    private float _guestZ = GUEST_INSIDE_Z;
    private float _elevatorX;
    private bool _isArriving;
    private bool _isCaught;
    private bool _wasRattling;
    private bool _wasPeeking;
    private float _arrivalX;
    private float _warningTime;
    private float _peekTime;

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

    private void OnDestroy()
    {
        _reactionTween?.Kill();
    }

    public void Init(int floor, int door, float elevatorX, Sprite starSprite, GameObject doorFrameModel, GameObject doorPanelModel, RuntimeAnimatorController guestController, RoomProps props)
    {
        _guestController = guestController;
        Floor = floor;
        Door = door;
        _elevatorX = elevatorX;
        BoxCollider area = gameObject.AddComponent<BoxCollider>();
        area.center = new Vector3(0f, HEIGHT / 2f, 0f);
        area.size = new Vector3(WIDTH, HEIGHT, DEPTH);

        _backWall = WorldFactory.CreateBlock(transform, "BackWall", PrimitiveType.Cube, new Vector3(0f, HEIGHT / 2f, DEPTH / 2f), new Vector3(WIDTH, HEIGHT, 0.1f), OPEN_COLOR, false);
        _sideWalls.Add(WorldFactory.CreateBlock(transform, "LeftWall", PrimitiveType.Cube, new Vector3(-ROOM_PITCH / 2f, HEIGHT / 2f, 0f), new Vector3(DIVIDER_WIDTH, HEIGHT, DEPTH), SIDE_COLOR, false));
        if (door == HotelConstants.ROOMS_PER_FLOOR)
        {
            _sideWalls.Add(WorldFactory.CreateBlock(transform, "RightWall", PrimitiveType.Cube, new Vector3(ROOM_PITCH / 2f, HEIGHT / 2f, 0f), new Vector3(DIVIDER_WIDTH, HEIGHT, DEPTH), SIDE_COLOR, false));
        }

        GameObject interior = new GameObject("Interior");
        interior.transform.SetParent(transform, false);
        _interior = interior.AddComponent<RoomInterior>();
        _interior.Init(props, floor * 7 + door);

        _guestRoot = new GameObject("Guest").transform;
        _guestRoot.SetParent(transform, false);
        _guestRoot.localPosition = new Vector3(DOOR_X, 0f, GUEST_INSIDE_Z);
        _guestRoot.gameObject.SetActive(false);
        _swearLabel = WorldFactory.CreateText(transform, "SwearLabel", "@#$%!", 2.8f, new Vector3(DOOR_X - 0.1f, 0.8f, GUEST_OUTSIDE_Z - 0.05f), new Vector2(1f, 0.4f));
        _swearLabel.textWrappingMode = TextWrappingModes.NoWrap;
        _swearLabel.color = ALERT_COLOR;
        _swearLabel.fontStyle = FontStyles.Bold;
        _swearLabel.gameObject.SetActive(false);

        InitFacade(doorFrameModel, doorPanelModel);
        InitPlate();
        InitStars(starSprite);
    }

    public void SetRoomIndex(int roomIndex)
    {
        RoomIndex = roomIndex;
        OccupantIndex = -1;
        _isArriving = false;
        _facade.SetActive(false);
        _interior.SetState(IsOpen, _isLoved, false, _isAbandoned);
        ClearFigure();
        _guestRoot.gameObject.SetActive(false);
        _swearLabel.gameObject.SetActive(false);
        _statusLabel.text = "";
        _starRow.gameObject.SetActive(false);
        _doorAngle = 0f;
        _guestZ = GUEST_INSIDE_Z;
        ApplyDoor(0f);
        SetWall(IsOpen ? OPEN_COLOR : CLOSED_COLOR);
        SetFacadeColor(FACADE_COLOR);
    }

    public void SetOccupant(int guestIndex, GuestDef guest, GameObject model, Material material)
    {
        bool isOccupied = guestIndex >= 0;
        if (isOccupied && OccupantIndex < 0)
        {
            _isArriving = true;
            _arrivalX = _elevatorX;
            _guestZ = GUEST_OUTSIDE_Z;
        }

        if (guestIndex != OccupantIndex)
        {
            ClearFigure();
            if (isOccupied)
            {
                CreateFigure(model, material);
            }
        }

        OccupantIndex = guestIndex;
        _isArriving &= isOccupied;
        _facade.SetActive(isOccupied && !_isArriving);
        _guestRoot.gameObject.SetActive(isOccupied);
        _guestTag.SetGuest(guest);
        _hasGuest = guest != null;
        _guestRoot.localPosition = _isArriving ? new Vector3(_arrivalX, 0f, GUEST_OUTSIDE_Z) : _guestRoot.localPosition;
    }

    public void SetScared(bool isScared)
    {
        _guestTag.SetScared(isScared);
    }

    public void SetStars(int count, bool isVisible)
    {
        _starRow.gameObject.SetActive(isVisible);
        SetStatus("", Color.white);
        for (int i = 0; i < _stars.Count; i++)
        {
            _stars[i].color = i < count ? STAR_ON_COLOR : STAR_OFF_COLOR;
        }
    }

    public void SetPreviewScale(bool isPreview)
    {
        _starRow.localScale = isPreview ? Vector3.one * 1.3f : Vector3.one;
    }

    public void RefreshPlate(Plate current, Plate initial, IReadOnlyList<ECellMark> marks, bool isFirstLocked)
    {
        _plate.Refresh(current, initial, marks, isFirstLocked);
    }

    public void SetUnscrew(float progress, bool isHeld)
    {
        _plate.SetUnscrew(progress, isHeld);
    }

    public void PlayCloseCall(string text)
    {
        _plate.PlayCloseCall(text);
    }

    public void SetCaught(bool isCaught)
    {
        _plate.SetCaught(isCaught);
        _isCaught = isCaught;
        SetFigurePose(isCaught ? EGuestPose.Angry : EGuestPose.Idle, FACE_CAMERA_YAW);
    }

    public void SetSwearing(bool isSwearing)
    {
        _swearLabel.gameObject.SetActive(isSwearing);
    }

    public void SetRoomLight(ERoomLight light, float seconds)
    {
        if (_isArriving)
        {
            TickArrival(seconds);
            return;
        }

        bool isFlicker = light == ERoomLight.Warning && Mathf.Sin(Time.time * WARNING_FLICKER_SPEED) < 0f;
        bool isLit = (light == ERoomLight.Awake || light == ERoomLight.Warning || light == ERoomLight.Peeking) && !isFlicker;
        WorldFactory.SetColor(_lightStrip, isLit ? LIGHT_ON_COLOR : LIGHT_OFF_COLOR);

        float targetAngle = light == ERoomLight.Peeking ? DOOR_OPEN_ANGLE : 0f;
        _doorAngle = Mathf.MoveTowards(_doorAngle, targetAngle, DOOR_SPEED * seconds);
        _warningTime = light == ERoomLight.Warning ? _warningTime + seconds : 0f;
        _peekTime = light == ERoomLight.Peeking ? _peekTime + seconds : 0f;
        bool isRattling = light == ERoomLight.Warning && _warningTime > SQUARE_SECONDS;
        bool isPeeking = light == ERoomLight.Peeking;
        if (isRattling && !_wasRattling)
        {
            AudioDirector.Instance.Play(ESound.DoorRattle);
        }

        if (isPeeking && !_wasPeeking)
        {
            AudioDirector.Instance.Play(ESound.DoorCreak, 1f, DOOR_CREAK_VOLUME);
        }

        _wasRattling = isRattling;
        _wasPeeking = isPeeking;
        float jiggle = isRattling ? Mathf.Sin(Time.time * JIGGLE_SPEED) * JIGGLE_ANGLE : 0f;
        ApplyDoor(_doorAngle + jiggle);
        SetLeak(light);

        bool isGuestOut = light == ERoomLight.Peeking && Mathf.Abs(_doorAngle) > Mathf.Abs(DOOR_OPEN_ANGLE) * 0.6f;
        _guestZ = Mathf.MoveTowards(_guestZ, isGuestOut ? GUEST_OUTSIDE_Z : GUEST_INSIDE_Z, GUEST_SPEED * seconds);
        _guestRoot.localPosition = new Vector3(DOOR_X, 0f, _guestZ);
        if (!_isCaught)
        {
            SetFigurePose(isGuestOut ? EGuestPose.Peek : EGuestPose.Idle, FACE_CAMERA_YAW);
        }
    }

    public void SetNightMode(bool isNight)
    {
        if (isNight)
        {
            if (_isArriving)
            {
                _isArriving = false;
                _facade.SetActive(true);
            }

            SetWall(DARK_COLOR);
            SetFacadeColor(FACADE_NIGHT_COLOR);
            WorldFactory.SetColor(_lightStrip, LIGHT_OFF_COLOR);
            _lightLeak.color = Color.clear;
            _lightFan.color = Color.clear;
            _swearLabel.gameObject.SetActive(false);
            _doorAngle = 0f;
            _guestZ = GUEST_INSIDE_Z;
            ApplyDoor(0f);
            _guestRoot.localPosition = new Vector3(DOOR_X, 0f, GUEST_INSIDE_Z);
            SetFigurePose(EGuestPose.Idle, FACE_CAMERA_YAW);
            _statusLabel.text = "";
            _starRow.gameObject.SetActive(false);
            return;
        }

        SetWall(IsOpen ? OPEN_COLOR : CLOSED_COLOR);
        SetFacadeColor(FACADE_COLOR);
    }

    public void SetResult(EStayResult result)
    {
        Color color = GetResultColor(result);
        WorldFactory.SetColor(_lightStrip, color);
        _lightLeak.color = Color.clear;
        _lightFan.color = new Color(color.r, color.g, color.b, 0.85f);
        _lightFan.transform.localScale = new Vector3(FAN_WIDTH, FAN_HEIGHT, 1f);
        SetFacadeColor(Color.Lerp(FACADE_NIGHT_COLOR, color, 0.55f));
        SetStars(GuestScorer.GetStars(result), true);
        SetStatus("", Color.white);
        _doorAngle = DOOR_OPEN_ANGLE;
        ApplyDoor(DOOR_OPEN_ANGLE);
        _guestZ = GUEST_OUTSIDE_Z;
        _guestRoot.localPosition = new Vector3(DOOR_X, 0f, GUEST_OUTSIDE_Z);
        SetFigurePose(GetResultPose(result), FACE_CAMERA_YAW);
    }

    private void InitFacade(GameObject doorFrameModel, GameObject doorPanelModel)
    {
        _facade = new GameObject("Facade");
        _facade.transform.SetParent(transform, false);
        Transform root = _facade.transform;
        float doorLeft = DOOR_X - DOOR_WIDTH / 2f;
        float doorRight = DOOR_X + DOOR_WIDTH / 2f;
        float wallLeft = -WIDTH / 2f;
        float wallRight = WIDTH / 2f;

        AddFacadePanel(root, "FacadeLeft", (wallLeft + doorLeft) / 2f, HEIGHT / 2f, doorLeft - wallLeft, HEIGHT);
        AddFacadePanel(root, "FacadeRight", (doorRight + wallRight) / 2f, HEIGHT / 2f, wallRight - doorRight, HEIGHT);
        AddFacadePanel(root, "FacadeLintel", DOOR_X, (DOOR_HEIGHT + HEIGHT) / 2f, DOOR_WIDTH, HEIGHT - DOOR_HEIGHT);

        if (doorFrameModel != null)
        {
            WorldFactory.CreateModel(root, "DoorFrame", doorFrameModel, new Vector3(DOOR_X, 0f, FACADE_Z - 0.02f), DOOR_HEIGHT + FRAME_MODEL_EXTRA, FRAME_MODEL_YAW);
        }
        else
        {
            WorldFactory.CreateBlock(root, "DoorFrameLeft", PrimitiveType.Cube, new Vector3(doorLeft, DOOR_HEIGHT / 2f, FACADE_Z - 0.02f), new Vector3(0.05f, DOOR_HEIGHT, 0.06f), FRAME_COLOR, false);
            WorldFactory.CreateBlock(root, "DoorFrameRight", PrimitiveType.Cube, new Vector3(doorRight, DOOR_HEIGHT / 2f, FACADE_Z - 0.02f), new Vector3(0.05f, DOOR_HEIGHT, 0.06f), FRAME_COLOR, false);
            WorldFactory.CreateBlock(root, "DoorFrameTop", PrimitiveType.Cube, new Vector3(DOOR_X, DOOR_HEIGHT, FACADE_Z - 0.02f), new Vector3(DOOR_WIDTH + 0.05f, 0.05f, 0.06f), FRAME_COLOR, false);
        }

        _doorHinge = new GameObject("DoorHinge").transform;
        _doorHinge.SetParent(root, false);
        _doorHinge.localPosition = new Vector3(doorRight, 0f, FACADE_Z);
        if (doorPanelModel != null)
        {
            WorldFactory.CreateModel(_doorHinge, "DoorPanel", doorPanelModel, new Vector3(-DOOR_WIDTH / 2f, 0f, 0f), DOOR_HEIGHT - 0.02f, 0f);
        }
        else
        {
            WorldFactory.CreateBlock(_doorHinge, "DoorPanel", PrimitiveType.Cube, new Vector3(-DOOR_WIDTH / 2f, DOOR_HEIGHT / 2f, 0f), new Vector3(DOOR_WIDTH - 0.02f, DOOR_HEIGHT - 0.04f, 0.03f), DOOR_COLOR, false);
        }

        _lightStrip = WorldFactory.CreateBlock(root, "DoorLightStrip", PrimitiveType.Quad, new Vector3(DOOR_X, 0.035f, FACADE_Z - 0.03f), new Vector3(DOOR_WIDTH * 0.9f, 0.05f, 1f), LIGHT_OFF_COLOR, false);

        GameObject leak = new GameObject("DoorLightLeak");
        leak.transform.SetParent(root, false);
        leak.transform.localPosition = new Vector3(DOOR_X, 0.03f, FACADE_Z - 0.03f);
        leak.transform.localScale = new Vector3(SQUARE_WIDTH, SQUARE_HEIGHT, 1f);
        _lightLeak = leak.AddComponent<SpriteRenderer>();
        _lightLeak.sprite = TempLightLeakSprite.Get();
        _lightLeak.color = Color.clear;

        GameObject fan = new GameObject("DoorLightFan");
        fan.transform.SetParent(root, false);
        fan.transform.localPosition = new Vector3(DOOR_X, 0.03f, FACADE_Z - 0.03f);
        _lightFan = fan.AddComponent<SpriteRenderer>();
        _lightFan.sprite = TempLightFanSprite.Get();
        _lightFan.color = Color.clear;

        _guestTag = new GameObject("GuestTag").AddComponent<RoomGuestTag>();
        _guestTag.transform.SetParent(root, false);
        _guestTag.transform.localPosition = new Vector3(0.4f, 0.74f, FACADE_Z - 0.08f);
        _guestTag.Init();
        _guestTag.gameObject.SetActive(false);
        _facade.SetActive(false);
    }

    private void AddFacadePanel(Transform root, string name, float x, float y, float width, float height)
    {
        _facadePanels.Add(WorldFactory.CreateBlock(root, name, PrimitiveType.Cube, new Vector3(x, y, FACADE_Z), new Vector3(width, height, FACADE_THICKNESS), FACADE_COLOR, false));
    }

    private void InitPlate()
    {
        GameObject plate = new GameObject("Plate");
        plate.transform.SetParent(transform, false);
        plate.transform.localPosition = new Vector3(0f, HEIGHT - 0.21f, -DEPTH / 2f - 0.05f);
        _plate = plate.AddComponent<PlateView>();
        _plate.Init(this);
    }

    private void InitStars(Sprite starSprite)
    {
        _statusLabel = WorldFactory.CreateText(transform, "StatusLabel", "", 2.6f, new Vector3(0.42f, 0.66f, -DEPTH / 2f - 0.1f), new Vector2(1.1f, 0.5f));
        _statusLabel.fontStyle = FontStyles.Bold;
        _statusLabel.textWrappingMode = TextWrappingModes.NoWrap;
        _reactionLabel = WorldFactory.CreateText(transform, "StarReaction", "", 3.4f, Vector3.zero, new Vector2(0.8f, 0.4f));
        _reactionLabel.fontStyle = FontStyles.Bold;
        WorldFactory.SetDigitFont(_reactionLabel);
        _reactionLabel.gameObject.SetActive(false);

        _starRow = new GameObject("StarRow").transform;
        _starRow.SetParent(transform, false);
        _starRow.localPosition = new Vector3(0.4f, 0.38f, -DEPTH / 2f - 0.1f);
        for (int i = 0; i < MAX_STARS; i++)
        {
            GameObject star = new GameObject($"Star{i + 1}");
            star.transform.SetParent(_starRow, false);
            star.transform.localPosition = new Vector3((i - 1) * STAR_SIZE * 1.05f, 0f, 0f);
            star.transform.localScale = Vector3.one * (STAR_SIZE / starSprite.bounds.size.x);
            SpriteRenderer renderer = star.AddComponent<SpriteRenderer>();
            renderer.sprite = starSprite;
            _stars.Add(renderer);
        }

        _starRow.gameObject.SetActive(false);
    }

    public void PlayStarReaction(int delta)
    {
        if (delta == 0)
        {
            return;
        }

        bool isUp = delta > 0;
        _reactionLabel.text = isUp ? $"+{delta}" : delta.ToString();
        _reactionLabel.color = isUp ? REACTION_UP_COLOR : REACTION_DOWN_COLOR;
        Vector3 start = _starRow.localPosition + REACTION_OFFSET;
        _reactionLabel.transform.localPosition = start;
        _reactionLabel.gameObject.SetActive(true);
        _reactionTween?.Kill();
        _starRow.localScale = Vector3.one;
        _reactionTween = DOTween.Sequence()
            .Join(_starRow.DOPunchScale(Vector3.one * REACTION_PUNCH, REACTION_SECONDS * 0.5f, 6))
            .Join(_reactionLabel.transform.DOLocalMoveY(start.y + REACTION_RISE, REACTION_SECONDS))
            .Join(_reactionLabel.DOFade(0f, REACTION_SECONDS).From(1f).SetEase(Ease.InQuad))
            .OnComplete(() => _reactionLabel.gameObject.SetActive(false));
        AudioDirector.Instance.Play(isUp ? ESound.Lucky : ESound.FearMatch, isUp ? 1.15f : 1f, REACTION_VOLUME);
    }

    private void SetStatus(string text, Color color)
    {
        _statusLabel.text = text;
        _statusLabel.color = color;
        _guestTag.gameObject.SetActive(_hasGuest && string.IsNullOrEmpty(text));
    }

    private void TickArrival(float seconds)
    {
        if (!Mathf.Approximately(_arrivalX, DOOR_X))
        {
            _arrivalX = Mathf.MoveTowards(_arrivalX, DOOR_X, WALK_SPEED * seconds);
        }
        else
        {
            _guestZ = Mathf.MoveTowards(_guestZ, GUEST_INSIDE_Z, ENTER_SPEED * seconds);
        }

        _guestRoot.localPosition = new Vector3(_arrivalX, 0f, _guestZ);
        bool isWalkingSideways = !Mathf.Approximately(_arrivalX, DOOR_X);
        SetFigurePose(EGuestPose.Walk, isWalkingSideways ? FACE_RIGHT_YAW : FACE_ROOM_YAW);
        if (_guestZ >= GUEST_INSIDE_Z)
        {
            _isArriving = false;
            _facade.SetActive(true);
            SetFigurePose(EGuestPose.Idle, FACE_CAMERA_YAW);
        }
    }

    public void SetFloorMood(bool isLoved, bool isAbandoned)
    {
        _isLoved = isLoved;
        _isAbandoned = isAbandoned;
        _interior.SetState(IsOpen, _isLoved, false, _isAbandoned);
    }

    public void SetCelebrate()
    {
        if (!IsOpen)
        {
            return;
        }

        _interior.SetState(true, _isLoved, true, false);
        _facade.SetActive(true);
        SetResult(EStayResult.Lucky);
        _starRow.gameObject.SetActive(false);
        _guestTag.gameObject.SetActive(false);
    }

    private void CreateFigure(GameObject model, Material material)
    {
        GameObject figure = new GameObject("GuestFigure");
        figure.transform.SetParent(_guestRoot, false);
        _figure = figure.AddComponent<GuestFigure>();
        _figure.Init(model, material, _guestController, GUEST_HEIGHT);
        _figure.SetYaw(FACE_CAMERA_YAW);
    }

    private void ClearFigure()
    {
        if (_figure != null)
        {
            Destroy(_figure.gameObject);
            _figure = null;
        }
    }

    private void SetFigurePose(EGuestPose pose, float yaw)
    {
        if (_figure == null)
        {
            return;
        }

        _figure.SetPose(pose);
        _figure.SetYaw(yaw);
    }

    private static EGuestPose GetResultPose(EStayResult result)
    {
        switch (result)
        {
            case EStayResult.Jackpot:
                return EGuestPose.Victory;
            case EStayResult.Lucky:
                return EGuestPose.Cheer;
            case EStayResult.Scared:
                return EGuestPose.Terrified;
            default:
                return EGuestPose.Idle;
        }
    }

    private void SetLeak(ERoomLight light)
    {
        float alpha = WARNING_LEAK_ALPHA;
        float width = LEAK_WIDTH;
        float height = WARNING_LEAK_HEIGHT;
        switch (light)
        {
            case ERoomLight.Awake:
                alpha = AWAKE_LEAK_ALPHA;
                width = SQUARE_WIDTH;
                height = SQUARE_HEIGHT;
                break;
            case ERoomLight.Warning:
                if (_warningTime <= SQUARE_SECONDS)
                {
                    width = SQUARE_WIDTH;
                    height = SQUARE_HEIGHT;
                    break;
                }

                float spill = Mathf.Clamp01((_warningTime - SQUARE_SECONDS) / SPILL_SECONDS);
                height = Mathf.Lerp(SQUARE_HEIGHT, WARNING_LEAK_HEIGHT, spill);
                break;
            case ERoomLight.Peeking:
                alpha = 0f;
                break;
            default:
                alpha = 0f;
                break;
        }

        _lightLeak.color = new Color(LEAK_COLOR.r, LEAK_COLOR.g, LEAK_COLOR.b, alpha);
        _lightLeak.transform.localScale = new Vector3(width, height, 1f);

        float spread = light == ERoomLight.Peeking ? Mathf.Clamp01(_peekTime / OPEN_SPREAD_SECONDS) : 0f;
        _lightFan.color = new Color(LEAK_COLOR.r, LEAK_COLOR.g, LEAK_COLOR.b, spread);
        _lightFan.transform.localScale = new Vector3(Mathf.Lerp(LEAK_WIDTH, FAN_WIDTH, spread), Mathf.Lerp(WARNING_LEAK_HEIGHT, FAN_HEIGHT, spread), 1f);
    }

    private void ApplyDoor(float angle)
    {
        _doorHinge.localRotation = Quaternion.Euler(0f, angle, 0f);
    }

    private void SetWall(Color color)
    {
        WorldFactory.SetColor(_backWall, color);
        bool isDark = color == DARK_COLOR;
        WorldFactory.SetGlow(_backWall, isDark ? Color.black : color * WALL_GLOW);
        foreach (Renderer wall in _sideWalls)
        {
            WorldFactory.SetGlow(wall, isDark ? Color.black : SIDE_COLOR * WALL_GLOW);
        }
    }

    private void SetFacadeColor(Color color)
    {
        foreach (Renderer panel in _facadePanels)
        {
            WorldFactory.SetColor(panel, color);
        }
    }

    private static Color GetResultColor(EStayResult result)
    {
        switch (result)
        {
            case EStayResult.Jackpot:
                return JACKPOT_COLOR;
            case EStayResult.Lucky:
                return LUCKY_COLOR;
            case EStayResult.Calm:
                return CALM_COLOR;
            default:
                return SCARED_COLOR;
        }
    }
}
