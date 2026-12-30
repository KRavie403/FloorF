using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UI_GameScreen : MonoBehaviour
{
    private const float REFERENCE_WIDTH = 1280f;
    private const float REFERENCE_HEIGHT = 720f;
    private const float QUEUE_HEIGHT = 116f;
    private const float QUEUE_SIDE_MARGIN = 8f;
    private const float GHOST_SCALE = 0.75f;
    private const float GHOST_WIDTH = 240f;
    private const float GHOST_HEIGHT = 104f;
    private const float GHOST_FONT_SIZE = 24f;

    [Header("Hierarchy")]
    [SerializeField]
    private HotelView _hotelView;

    [Header("Project - UI")]
    [SerializeField]
    private Sprite _guestCardSprite;

    // Same order as HotelView's believer looks.
    [SerializeField]
    private List<Sprite> _believerSprites = new List<Sprite>();

    [SerializeField]
    private Sprite _collectorSprite;

    [SerializeField]
    private Sprite _skepticSprite;

    [SerializeField]
    private Sprite _newspaperSprite;

    [SerializeField]
    private Sprite _noteSprite;

    [SerializeField]
    private Sprite _titleSprite;

    [SerializeField]
    private Sprite _bellPullSprite;

    [SerializeField]
    private Sprite _resumeIcon;

    [SerializeField]
    private Sprite _titleIcon;

    [SerializeField]
    private Sprite _logoSprite;

    [SerializeField]
    private Sprite _buttonSprite;

    [SerializeField]
    private Sprite _panelSprite;

    [SerializeField]
    private Sprite _roundButtonSprite;

    [SerializeField]
    private Sprite _elevatorPanelSprite;

    [SerializeField]
    private Sprite _bannerSprite;

    [SerializeField]
    private Sprite _skipIcon;

    [SerializeField]
    private Sprite _boardSprite;

    [SerializeField]
    private Sprite _deskSprite;

    [SerializeField]
    private Sprite _deskBellSprite;

    [Header("Project - Fonts")]
    [SerializeField]
    private TMP_FontAsset _displayFont;

    [SerializeField]
    private TMP_FontAsset _digitFont;

    [SerializeField]
    private TMP_FontAsset _newspaperFont;

    [Header("Project - Data")]
    [SerializeField]
    private TextAsset _englishStrings;

    [SerializeField]
    private TextAsset _koreanStrings;

    [Header("Project - Models")]
    [SerializeField]
    private GameObject _cloverModel;

    [SerializeField]
    private DeskModels _deskModels = new DeskModels();

    [Header("Project - Cursors")]
    [SerializeField]
    private Texture2D _arrowCursor;

    [SerializeField]
    private Texture2D _pointCursor;

    [SerializeField]
    private Texture2D _screwdriverCursor;

    private void Awake()
    {
        Localization.Instance.Init(_englishStrings, _koreanStrings);
        UIFactory.InitSkin(_buttonSprite, _panelSprite, _roundButtonSprite, _displayFont, _digitFont);
        InitEventSystem();
        RectTransform canvas = InitCanvas();
        GuestPortraits portraits = new GuestPortraits(_believerSprites, _collectorSprite, _skepticSprite);

        RectTransform deskArea = UIFactory.CreateRect(canvas, "FrontDesk");
        deskArea.anchorMin = new Vector2(0f, 0f);
        deskArea.anchorMax = new Vector2(1f, 0f);
        deskArea.pivot = new Vector2(0.5f, 0f);
        deskArea.offsetMin = new Vector2(QUEUE_SIDE_MARGIN, 8f);
        deskArea.offsetMax = new Vector2(-QUEUE_SIDE_MARGIN, 8f + QUEUE_HEIGHT);
        Image deskBackground = deskArea.gameObject.AddComponent<Image>();
        deskBackground.color = new Color(0.08f, 0.09f, 0.12f, 0.6f);
        if (_deskSprite != null)
        {
            deskBackground.sprite = _deskSprite;
            deskBackground.type = Image.Type.Sliced;
            deskBackground.pixelsPerUnitMultiplier = _deskSprite.rect.height / QUEUE_HEIGHT;
            deskBackground.color = Color.white;
        }
        UI_FrontDesk frontDesk = deskArea.gameObject.AddComponent<UI_FrontDesk>();
        frontDesk.Init(_guestCardSprite, portraits, _deskSprite != null);

        UI_Hud hud = UIFactory.CreateRect(canvas, "Hud").gameObject.AddComponent<UI_Hud>();
        UIFactory.Stretch((RectTransform)hud.transform);
        hud.Init(_newspaperSprite, _boardSprite, _deskBellSprite, _screwdriverCursor);

        UI_StoryHint hint = UIFactory.CreateRect(canvas, "StoryHint").gameObject.AddComponent<UI_StoryHint>();
        UIFactory.Stretch((RectTransform)hint.transform);
        hint.Init(frontDesk, hud, _bannerSprite);
        // Warning messages draw above the hint banner but below the screens created after it.
        hud.MessageRoot.SetParent(canvas, false);
        hud.MessageRoot.SetAsLastSibling();

        RectTransform ghost = InitDragGhost(canvas, _guestCardSprite);
        DragController drag = gameObject.AddComponent<DragController>();
        drag.Init(_hotelView, ghost, ghost.Find("Portrait").GetComponent<Image>(), portraits);
        CursorController cursor = gameObject.AddComponent<CursorController>();
        cursor.Init(drag, _arrowCursor, _pointCursor, _screwdriverCursor);

        UI_DigitPicker picker = UIFactory.CreateRect(canvas, "DigitPicker").gameObject.AddComponent<UI_DigitPicker>();
        UIFactory.Stretch((RectTransform)picker.transform);
        picker.Init(_boardSprite);

        UI_NightResult result = UIFactory.CreateRect(canvas, "NightResult").gameObject.AddComponent<UI_NightResult>();
        UIFactory.Stretch((RectTransform)result.transform);
        result.Init(_boardSprite);

        UI_SuspensionCutscene suspension = UIFactory.CreateRect(canvas, "SuspensionCutscene").gameObject.AddComponent<UI_SuspensionCutscene>();
        UIFactory.Stretch((RectTransform)suspension.transform);
        suspension.Init();

        UI_Opening opening = UIFactory.CreateRect(canvas, "Opening").gameObject.AddComponent<UI_Opening>();
        UIFactory.Stretch((RectTransform)opening.transform);
        CloverCloseUp cloverCloseUp = new GameObject("CloverCloseUp").AddComponent<CloverCloseUp>();
        cloverCloseUp.transform.SetParent(transform, false);
        cloverCloseUp.Init(_cloverModel, UI_Opening.BLACK);
        opening.Init(_hotelView, _noteSprite, _elevatorPanelSprite, _skipIcon, cloverCloseUp);

        UI_Ending ending = UIFactory.CreateRect(canvas, "Ending").gameObject.AddComponent<UI_Ending>();
        UIFactory.Stretch((RectTransform)ending.transform);
        EndingDesk endingDesk = new GameObject("EndingDesk").AddComponent<EndingDesk>();
        endingDesk.transform.SetParent(transform, false);
        endingDesk.Init(_deskModels, _newspaperSprite, _newspaperFont);
        ending.Init(_hotelView, cloverCloseUp, endingDesk, _noteSprite);

        UI_Title title = UIFactory.CreateRect(canvas, "Title").gameObject.AddComponent<UI_Title>();
        UIFactory.Stretch((RectTransform)title.transform);
        title.Init(_titleSprite, _logoSprite);

        UI_Settings settings = UIFactory.CreateRect(canvas, "Settings").gameObject.AddComponent<UI_Settings>();
        UIFactory.Stretch((RectTransform)settings.transform);
        settings.Init(_bellPullSprite, _resumeIcon, _titleIcon);

        ending.AddScreenPart(deskArea.gameObject);
        ending.AddScreenPart(hud.gameObject);
        ending.AddScreenPart(hint.gameObject);
        ending.AddScreenPart(settings.gameObject);
    }

    private void InitEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            InputSystemUIInputModule module = eventSystem.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        Camera mainCamera = _hotelView.MainCamera;
        if (mainCamera.GetComponent<PhysicsRaycaster>() == null)
        {
            mainCamera.gameObject.AddComponent<PhysicsRaycaster>();
        }
    }

    private RectTransform InitCanvas()
    {
        GameObject canvasObject = new GameObject("GameCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(REFERENCE_WIDTH, REFERENCE_HEIGHT);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return (RectTransform)canvasObject.transform;
    }

    private static RectTransform InitDragGhost(RectTransform canvas, Sprite cardSprite)
    {
        Image ghost = UIFactory.CreatePanel(canvas, "DragGhost", new Color(1f, 1f, 1f, 0.9f));
        UI_GuestCard.SetCardSprite(ghost, cardSprite);
        ghost.raycastTarget = false;
        RectTransform rect = ghost.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(-0.25f, 0.5f);
        rect.sizeDelta = new Vector2(GHOST_WIDTH, GHOST_HEIGHT);
        rect.localScale = Vector3.one * GHOST_SCALE;
        UI_GuestCard.CreatePortrait(rect);
        TextMeshProUGUI label = UIFactory.CreateText(rect, "DragGhostText", "", 16f, TextAlignmentOptions.Center);
        label.rectTransform.anchorMin = new Vector2(UI_GuestCard.PORTRAIT_WIDTH_RATIO, 0f);
        label.margin = new Vector4(0f, 10f, 30f, 20f);
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.enableAutoSizing = true;
        label.fontSizeMin = 9f;
        label.fontSizeMax = GHOST_FONT_SIZE;
        label.color = UI_GuestCard.TEXT_COLOR;
        return rect;
    }
}
