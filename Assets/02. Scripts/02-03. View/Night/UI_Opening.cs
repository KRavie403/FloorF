using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Opening : MonoBehaviour
{
    private const float COUNT_SECONDS = 0.9f;
    private const int MISSING_COUNT = 4;
    private const int FIRST_COUNT = 5;
    private const float NUMBER_PUNCH = 0.15f;
    private const float IRIS_SIZE = 380f;
    private const float RING_SIZE = IRIS_SIZE + 24f;
    private const float SKIP_WIDTH = 150f;
    private const float SKIP_HEIGHT = 44f;
    private const float IRIS_FADE_SECONDS = 0.12f;
    private const float IRIS_HOLD_SECONDS = 0.5f;
    private const float FLOOR_BUTTON_SIZE = 76f;
    private const float FLOOR_BUTTON_GAP = 14f;
    private const float PLATE_HEIGHT = 470f;
    private const float PLATE_BUTTON_RATIO = 0.33f;
    private const float PLATE_SOCKET_TOP = 0.209f;
    private const float PLATE_SOCKET_STEP = 0.198f;
    private const float FLICKER_SECONDS = 0.08f;
    private const int FLICKER_LOOPS = 10;
    private const float F_WAIT_SECONDS = 1.4f;
    private const float NOTE_WIDTH = 640f;
    private const float NOTE_ASPECT = 591f / 762f;
    private const float NOTE_DROP_HEIGHT = 700f;
    private const float NOTE_DROP_SECONDS = 0.8f;
    private const float NOTE_FLIP_SECONDS = 0.3f;
    private const float NOTE_SLIDE_TILT = 6f;
    private const float GUIDE_TILT = -3f;
    private const float GUIDE_FONT_SIZE = 18f;
    private const float NOTE_FONT_SIZE = 19f;
    private const float GUIDE_TITLE_SIZE = 26f;
    private const float NOTE_BACK_TILT = 4f;

    private static readonly Vector4 NOTE_MARGIN = new Vector4(134f, 140f, 60f, 0f);
    private static readonly List<float> NOTE_LINE_GAPS = new List<float> { 54f, 32f, 33f, 57f, 31f };
    private static readonly List<float> GUIDE_LINE_GAPS = new List<float> { 32f, 33f, 57f, 31f };
    private static readonly Vector4 GUIDE_MARGIN = new Vector4(134f, 195f, 94f, 0f);
    private static readonly Vector4 GUIDE_TITLE_MARGIN = new Vector4(190f, 116f, 40f, 0f);
    private static readonly Vector2 GUIDE_OFFSET = new Vector2(28f, -22f);
    private static readonly Vector2 NOTE_BACK_OFFSET = new Vector2(-26f, 20f);
    private static readonly Vector2 NOTE_SLIDE_POSITION = new Vector2(-300f, 30f);
    private const float FADE_SECONDS = 0.7f;
    private const string F_LABEL = "F";

    public static readonly Color BLACK = new Color(0.03f, 0.03f, 0.04f, 1f);
    private static readonly Color LEADER_COLOR = new Color(0.55f, 0.55f, 0.52f, 1f);
    private static readonly Color SWEEP_COLOR = new Color(0.55f, 0.55f, 0.52f, 0.16f);
    private static readonly Color PANEL_COLOR = new Color(0.45f, 0.36f, 0.2f, 1f);
    private static readonly Color FLOOR_COLOR = new Color(0.86f, 0.78f, 0.58f, 1f);
    private static readonly Color FLOOR_FACE_COLOR = new Color(1f, 0.95f, 0.82f, 1f);
    private static readonly Color FLOOR_LIT_COLOR = new Color(1f, 0.85f, 0.35f, 1f);
    private static readonly Color F_DARK_COLOR = new Color(0.35f, 0.12f, 0.1f, 1f);
    private static readonly Color INK_COLOR = new Color(0.22f, 0.14f, 0.08f, 1f);
    private static readonly Color RING_GOLD_COLOR = new Color(0.72f, 0.52f, 0.2f, 1f);
    private static readonly Color CAPTION_COLOR = new Color(1f, 0.92f, 0.7f, 1f);

    private readonly List<Image> _floorImages = new List<Image>();
    private Color _floorColor = FLOOR_COLOR;
    private HotelView _hotelView;
    private CloverCloseUp _cloverCloseUp;
    private GameObject _layer;
    private CanvasGroup _group;
    private GameObject _countdown;
    private TextMeshProUGUI _number;
    private RectTransform _iris;
    private CanvasGroup _irisGroup;
    private GameObject _elevator;
    private TextMeshProUGUI _caption;
    private RectTransform _letters;
    private RectTransform _note;
    private GameObject _noteText;
    private TextMeshProUGUI _noteBody;
    private TextMeshProUGUI _guideBody;
    private TextMeshProUGUI _guideTitle;
    private bool _isGuideShown;
    private TextMeshProUGUI _notePrompt;
    private UniTaskCompletionSource _floorChoice;
    private UniTaskCompletionSource _noteClick;
    private CancellationTokenSource _skipSource;
    private Tween _numberTween;
    private Tween _sweepTween;
    private Image _sweep;
    private GameObject _skipButton;
    private Tween _irisTween;
    private Tween _flickerTween;
    private Tween _noteTween;
    private Tween _fadeTween;
    private CancellationToken _destroyToken;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
    }

    private void OnDisable()
    {
        _numberTween?.Kill();
        _sweepTween?.Kill();
        _irisTween?.Kill();
        _flickerTween?.Kill();
        _noteTween?.Kill();
        _fadeTween?.Kill();
        Cursor.visible = true;
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    private void OnDestroy()
    {
        _skipSource?.Cancel();
        _skipSource?.Dispose();
    }

    public void Init(HotelView hotelView, Sprite noteSprite, Sprite elevatorPanelSprite, Sprite skipIcon, CloverCloseUp cloverCloseUp)
    {
        _hotelView = hotelView;
        _cloverCloseUp = cloverCloseUp;
        _destroyToken = this.GetCancellationTokenOnDestroy();
        Image blocker = UIFactory.CreatePanel(transform, "OpeningBlocker", BLACK);
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;
        _group = _layer.AddComponent<CanvasGroup>();

        InitCountdown(blocker.transform);
        InitElevator(blocker.transform, elevatorPanelSprite);
        InitNote(blocker.transform, noteSprite);

        InitSkip(blocker.transform, skipIcon);
        ShowPart(_countdown);
        _layer.SetActive(false);
    }

    private void InitSkip(Transform parent, Sprite arrowSprite)
    {
        Button skip = UIFactory.CreateButton(parent, "SkipButton", "", 24f, Skip);
        LocalizedText.Attach(skip.GetComponentInChildren<TextMeshProUGUI>(), arrowSprite == null ? "opening.skip_arrow" : "opening.skip");
        _skipButton = skip.gameObject;
        RectTransform rect = (RectTransform)skip.transform;
        UIFactory.SetRect(rect, new Vector2(1f, 0f), new Vector2(-20f, 18f), new Vector2(SKIP_WIDTH, SKIP_HEIGHT));
        Image hitArea = skip.GetComponent<Image>();
        hitArea.sprite = null;
        hitArea.color = Color.clear;
        TextMeshProUGUI label = skip.GetComponentInChildren<TextMeshProUGUI>();
        label.margin = new Vector4(0f, 0f, arrowSprite == null ? 0f : SKIP_HEIGHT, 0f);
        label.alignment = TextAlignmentOptions.Right;
        label.color = CAPTION_COLOR;
        label.enableAutoSizing = false;
        label.fontSize = 24f;
        if (arrowSprite == null)
        {
            return;
        }

        Image arrow = UIFactory.CreatePanel(rect, "SkipArrow", Color.white);
        arrow.sprite = arrowSprite;
        arrow.preserveAspect = true;
        arrow.raycastTarget = false;
        arrow.color = CAPTION_COLOR;
        UIFactory.SetRect(arrow.rectTransform, new Vector2(1f, 0.5f), Vector2.zero, new Vector2(SKIP_HEIGHT - 8f, SKIP_HEIGHT - 8f));
    }

    private void InitCountdown(Transform parent)
    {
        RectTransform root = UIFactory.CreateRect(parent, "Countdown");
        UIFactory.Stretch(root);
        _countdown = root.gameObject;
        _sweep = UIFactory.CreatePanel(root, "LeaderSweep", SWEEP_COLOR);
        _sweep.sprite = TempCircleSprite.Get();
        _sweep.type = Image.Type.Filled;
        _sweep.fillMethod = Image.FillMethod.Radial360;
        _sweep.fillOrigin = (int)Image.Origin360.Top;
        _sweep.fillClockwise = true;
        _sweep.raycastTarget = false;
        UIFactory.SetRect(_sweep.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(IRIS_SIZE, IRIS_SIZE));
        _sweep.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        Image ring = UIFactory.CreatePanel(root, "LeaderRing", LEADER_COLOR);
        ring.sprite = TempRingSprite.Get();
        ring.raycastTarget = false;
        UIFactory.SetRect(ring.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(RING_SIZE, RING_SIZE));
        ring.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        _number = UIFactory.CreateText(root, "CountdownNumber", "", 200f, TextAlignmentOptions.Center);
        _number.color = LEADER_COLOR;
        UIFactory.SetDisplayFont(_number);

        _iris = UIFactory.CreateRect(root, "CloverIris");
        UIFactory.SetRect(_iris, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(IRIS_SIZE, IRIS_SIZE));
        _iris.pivot = new Vector2(0.5f, 0.5f);
        _iris.SetAsFirstSibling();
        _irisGroup = _iris.gameObject.AddComponent<CanvasGroup>();
        Image circle = _iris.gameObject.AddComponent<Image>();
        circle.sprite = TempCircleSprite.Get();
        circle.raycastTarget = false;
        Mask mask = _iris.gameObject.AddComponent<Mask>();
        mask.showMaskGraphic = false;
        RawImage view = UIFactory.CreateRect(_iris, "CloverView").gameObject.AddComponent<RawImage>();
        UIFactory.Stretch(view.rectTransform);
        view.texture = _cloverCloseUp.Texture;
        view.raycastTarget = false;
        HideIris();
    }

    private void InitElevator(Transform parent, Sprite panelSprite)
    {
        if (panelSprite != null)
        {
            InitElevatorPlate(parent, panelSprite);
            return;
        }

        RectTransform root = UIFactory.CreateRect(parent, "ElevatorPanel");
        UIFactory.Stretch(root);
        _elevator = root.gameObject;

        TextMeshProUGUI question = UIFactory.CreateText(root, "WhichFloorText", "", 40f, TextAlignmentOptions.Center);
        LocalizedText.Attach(question, "opening.which_floor");
        UIFactory.SetRect(question.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 250f), new Vector2(600f, 60f));
        question.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        float panelHeight = HotelConstants.FLOOR_COUNT * (FLOOR_BUTTON_SIZE + FLOOR_BUTTON_GAP) + FLOOR_BUTTON_GAP;
        Image panel = UIFactory.CreatePanel(root, "ButtonPlate", PANEL_COLOR);
        UIFactory.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 10f), new Vector2(FLOOR_BUTTON_SIZE + FLOOR_BUTTON_GAP * 2f, panelHeight));
        panel.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        for (int floor = HotelConstants.FLOOR_COUNT; floor >= 1; floor--)
        {
            int captured = floor;
            string label = floor == HotelConstants.FLOOR_COUNT ? F_LABEL : floor.ToString();
            Button button = UIFactory.CreateButton(panel.transform, $"FloorButton{label}", label, 40f, () => ChooseFloor(captured), false);
            RectTransform rect = (RectTransform)button.transform;
            float y = -FLOOR_BUTTON_GAP - (HotelConstants.FLOOR_COUNT - floor) * (FLOOR_BUTTON_SIZE + FLOOR_BUTTON_GAP);
            UIFactory.SetRect(rect, new Vector2(0.5f, 1f), new Vector2(0f, y), new Vector2(FLOOR_BUTTON_SIZE, FLOOR_BUTTON_SIZE));
            Image image = button.GetComponent<Image>();
            image.color = _floorColor;
            button.GetComponentInChildren<TextMeshProUGUI>().color = INK_COLOR;
            _floorImages.Add(image);
        }

        _caption = UIFactory.CreateText(root, "FloorCaption", "", 26f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_caption.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -250f), new Vector2(800f, 50f));
        _caption.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        _caption.color = CAPTION_COLOR;
    }

    private void InitElevatorPlate(Transform parent, Sprite panelSprite)
    {
        RectTransform root = UIFactory.CreateRect(parent, "ElevatorPanel");
        UIFactory.Stretch(root);
        _elevator = root.gameObject;

        TextMeshProUGUI question = UIFactory.CreateText(root, "WhichFloorText", "", 40f, TextAlignmentOptions.Center);
        LocalizedText.Attach(question, "opening.which_floor");
        UIFactory.SetRect(question.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 290f), new Vector2(600f, 60f));
        question.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        UIFactory.SetDisplayFont(question);

        float plateWidth = PLATE_HEIGHT * panelSprite.rect.width / panelSprite.rect.height;
        Image plate = UIFactory.CreatePanel(root, "ButtonPlate", Color.white);
        plate.sprite = panelSprite;
        UIFactory.SetRect(plate.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 20f), new Vector2(plateWidth, PLATE_HEIGHT));
        plate.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        _floorColor = Color.white;
        float buttonSize = plateWidth * PLATE_BUTTON_RATIO;
        for (int floor = HotelConstants.FLOOR_COUNT; floor >= 1; floor--)
        {
            int captured = floor;
            int slot = HotelConstants.FLOOR_COUNT - floor;
            string label = floor == HotelConstants.FLOOR_COUNT ? F_LABEL : floor.ToString();
            Button button = UIFactory.CreateButton(plate.transform, $"FloorButton{label}", label, 36f, () => ChooseFloor(captured), false);
            SetThinRing(button);
            RectTransform rect = (RectTransform)button.transform;
            float y = -PLATE_SOCKET_TOP - slot * PLATE_SOCKET_STEP;
            UIFactory.SetRect(rect, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(buttonSize, buttonSize));
            rect.anchorMin = new Vector2(0.5f, 1f + y);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = new Vector2(0.5f, 0.5f);
            _floorImages.Add(button.GetComponent<Image>());
        }

        _floorColor = FLOOR_FACE_COLOR;
        _caption = UIFactory.CreateText(root, "FloorCaption", "", 26f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_caption.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -270f), new Vector2(800f, 50f));
        _caption.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        _caption.color = CAPTION_COLOR;
    }

    private static void SetThinRing(Button button)
    {
        Image face = button.GetComponent<Image>();
        face.sprite = TempCircleSprite.Get();
        face.color = Color.white;
        face.type = Image.Type.Simple;
        Image ring = UIFactory.CreatePanel(button.transform, "Ring", RING_GOLD_COLOR);
        ring.sprite = TempRingSprite.Get();
        ring.raycastTarget = false;
        UIFactory.Stretch(ring.rectTransform);
        ring.transform.SetAsFirstSibling();
        TextMeshProUGUI label = button.GetComponentInChildren<TextMeshProUGUI>();
        label.color = INK_COLOR;
        label.margin = Vector4.zero;
        UIFactory.SetDigitFont(label);
    }

    private void InitNote(Transform parent, Sprite noteSprite)
    {
        _letters = UIFactory.CreateRect(parent, "GrandmaLetters");
        UIFactory.SetRect(_letters, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(NOTE_WIDTH, NOTE_WIDTH * NOTE_ASPECT));
        _letters.pivot = new Vector2(0.5f, 0.5f);

        RectTransform guidePage = CreateLetterPage("GrandmaGuide", noteSprite, "", GUIDE_FONT_SIZE, GUIDE_MARGIN);
        guidePage.anchoredPosition = GUIDE_OFFSET;
        guidePage.localEulerAngles = new Vector3(0f, 0f, GUIDE_TILT);
        _guideBody = guidePage.GetChild(0).GetComponent<TextMeshProUGUI>();
        _guideBody.enableAutoSizing = false;
        _guideBody.alignment = TextAlignmentOptions.Top;
        _guideTitle = UIFactory.CreateText(guidePage, "GrandmaGuideTitle", "", GUIDE_TITLE_SIZE, TextAlignmentOptions.Top);
        _guideTitle.margin = GUIDE_TITLE_MARGIN;
        _guideTitle.fontStyle = FontStyles.Italic;
        _guideTitle.color = INK_COLOR;

        _note = CreateLetterPage("GrandmaNote", noteSprite, "", NOTE_FONT_SIZE, NOTE_MARGIN);
        _noteText = _note.GetChild(0).gameObject;
        _noteBody = _noteText.GetComponent<TextMeshProUGUI>();
        _noteBody.enableAutoSizing = false;
        _noteBody.alignment = TextAlignmentOptions.TopLeft;
        RefreshLetters();

        _notePrompt = UIFactory.CreateText(parent, "NotePrompt", Localization.Get("opening.prompt_note"), 22f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_notePrompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(600f, 40f));
        _notePrompt.color = CAPTION_COLOR;
    }

    public static void SetNoteText(TMP_Text body, string lines)
    {
        body.text = BuildRuledText(lines, NOTE_LINE_GAPS, NOTE_FONT_SIZE);
    }

    private void RefreshLetters()
    {
        SetNoteText(_noteBody, StoryLines.NoteLines);
        _guideBody.text = BuildRuledText(StoryLines.GuideBody, GUIDE_LINE_GAPS, GUIDE_FONT_SIZE);
        _guideTitle.text = $"<b>{StoryLines.GuideTitle}</b>";
    }

    public static RectTransform CreateStandaloneNote(Transform parent, string name, Sprite noteSprite, string lines)
    {
        Image page = UIFactory.CreatePanel(parent, name, Color.white);
        page.sprite = noteSprite;
        page.raycastTarget = false;
        RectTransform rect = page.rectTransform;
        UIFactory.SetRect(rect, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(NOTE_WIDTH, NOTE_WIDTH * NOTE_ASPECT));
        rect.pivot = new Vector2(0.5f, 0.5f);

        string text = BuildRuledText(lines, NOTE_LINE_GAPS, NOTE_FONT_SIZE);
        TextMeshProUGUI body = UIFactory.CreateText(rect, $"{name}Text", text, NOTE_FONT_SIZE, TextAlignmentOptions.TopLeft);
        body.margin = NOTE_MARGIN;
        body.fontStyle = FontStyles.Italic;
        body.color = INK_COLOR;
        return rect;
    }

    private static string BuildRuledText(string body, List<float> gaps, float fontSize)
    {
        string[] lines = body.Split('\n');
        System.Text.StringBuilder builder = new System.Text.StringBuilder();
        for (int i = 0; i < lines.Length; i++)
        {
            if (i < gaps.Count)
            {
                builder.Append("<line-height=").Append((gaps[i] / fontSize).ToString("F2", System.Globalization.CultureInfo.InvariantCulture)).Append("em>");
            }

            builder.Append(lines[i]);
            if (i < lines.Length - 1)
            {
                builder.Append('\n');
            }
        }

        return builder.ToString();
    }

    private RectTransform CreateLetterPage(string name, Sprite noteSprite, string text, float fontSize, Vector4 margin)
    {
        Image page = UIFactory.CreatePanel(_letters, name, Color.white);
        page.sprite = noteSprite;
        RectTransform rect = page.rectTransform;
        UIFactory.Stretch(rect);
        Button button = page.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(ClickNote);

        TextMeshProUGUI body = UIFactory.CreateText(rect, $"{name}Text", text, fontSize, TextAlignmentOptions.Center);
        body.margin = margin;
        body.enableAutoSizing = true;
        body.fontSizeMin = 12f;
        body.fontSizeMax = fontSize;
        body.fontStyle = FontStyles.Italic;
        body.color = INK_COLOR;
        return rect;
    }

    private void HandleState(EGameState state)
    {
        if (state == EGameState.Opening)
        {
            PlayAsync().Forget();
        }
    }

    private async UniTaskVoid PlayAsync()
    {
        _skipSource?.Dispose();
        _skipSource = CancellationTokenSource.CreateLinkedTokenSource(_destroyToken);
        CancellationToken token = _skipSource.Token;
        _layer.SetActive(true);
        _group.alpha = 1f;
        ShowPart(_countdown);
        try
        {
            _skipButton.SetActive(false);
            AudioDirector.Instance.SetLoop(ESound.Projector, true);
            Cursor.visible = false;
            await PlayCountdownAsync(token);
            Cursor.visible = true;
            AudioDirector.Instance.SetLoop(ESound.Projector, false);
            _skipButton.SetActive(true);
            await PlayElevatorAsync(token);
            await PlayNoteAsync(token);
        }
        catch (OperationCanceledException)
        {
            if (_destroyToken.IsCancellationRequested)
            {
                return;
            }
        }

        FinishOpening();
    }

    private async UniTask PlayCountdownAsync(CancellationToken token)
    {
        for (int count = FIRST_COUNT; count >= 1; count--)
        {
            bool isMissing = count == MISSING_COUNT;
            _number.text = isMissing ? "" : count.ToString();
            if (!isMissing)
            {
                AudioDirector.Instance.PlayDigit(count, 0);
            }
            _number.rectTransform.localScale = Vector3.one;
            _numberTween?.Kill();
            _sweepTween?.Kill();
            _sweep.fillAmount = 0f;
            _sweep.gameObject.SetActive(!isMissing);
            if (!isMissing)
            {
                _sweepTween = _sweep.DOFillAmount(1f, COUNT_SECONDS).SetEase(Ease.Linear);
            }

            if (isMissing)
            {
                PlayIris();
            }
            else
            {
                _numberTween = _number.rectTransform.DOPunchScale(Vector3.one * NUMBER_PUNCH, COUNT_SECONDS * 0.5f, 1);
            }

            await UniTask.Delay(TimeSpan.FromSeconds(COUNT_SECONDS), cancellationToken: token);
        }
    }

    private async UniTask PlayElevatorAsync(CancellationToken token)
    {
        ShowPart(_elevator);
        _caption.text = "";
        foreach (Image image in _floorImages)
        {
            image.color = _floorColor;
        }

        _floorChoice = new UniTaskCompletionSource();
        await _floorChoice.Task.AttachExternalCancellation(token);
        await UniTask.Delay(TimeSpan.FromSeconds(F_WAIT_SECONDS), cancellationToken: token);
    }

    private async UniTask PlayNoteAsync(CancellationToken token)
    {
        ShowPart(_letters.gameObject);
        _notePrompt.gameObject.SetActive(true);
        RefreshLetters();
        _notePrompt.text = Localization.Get("opening.prompt_letter");
        _isGuideShown = false;
        _note.SetAsLastSibling();
        _note.anchoredPosition = Vector2.zero;
        _note.localEulerAngles = Vector3.zero;
        _note.localScale = Vector3.one;
        _noteText.SetActive(true);
        _letters.anchoredPosition = new Vector2(0f, NOTE_DROP_HEIGHT);
        _noteTween?.Kill();
        _noteTween = _letters.DOAnchorPos(Vector2.zero, NOTE_DROP_SECONDS).SetEase(Ease.OutBack);
        _noteClick = new UniTaskCompletionSource();
        await _noteClick.Task.AttachExternalCancellation(token);
    }

    private void ChooseFloor(int floor)
    {
        if (_floorChoice is null)
        {
            return;
        }

        Image image = _floorImages[HotelConstants.FLOOR_COUNT - floor];
        if (floor != HotelConstants.FLOOR_COUNT)
        {
            image.color = FLOOR_LIT_COLOR;
            AudioDirector.Instance.Play(ESound.ElevatorDing);
            _caption.text = Localization.Format("opening.caption_floor", floor);
            return;
        }

        _caption.text = Localization.Get("opening.caption_f");
        AudioDirector.Instance.Play(ESound.Scared);
        _flickerTween?.Kill();
        image.color = _floorColor;
        _flickerTween = image.DOColor(F_DARK_COLOR, FLICKER_SECONDS).SetLoops(FLICKER_LOOPS, LoopType.Yoyo).OnComplete(() => image.color = F_DARK_COLOR);
        _floorChoice.TrySetResult();
    }

    private void PlayIris()
    {
        _irisTween?.Kill();
        _iris.gameObject.SetActive(true);
        _irisGroup.alpha = 0f;
        _cloverCloseUp.SetVisible(true);
        _irisTween = DOTween.Sequence()
            .Append(_irisGroup.DOFade(1f, IRIS_FADE_SECONDS))
            .AppendInterval(IRIS_HOLD_SECONDS)
            .Append(_irisGroup.DOFade(0f, IRIS_FADE_SECONDS))
            .OnComplete(HideIris);
    }

    private void HideIris()
    {
        _iris.gameObject.SetActive(false);
        _cloverCloseUp.SetVisible(false);
    }

    private void ClickNote()
    {
        AudioDirector audio = AudioDirector.Instance;
        audio.Play(audio.HasClip(ESound.PaperFlip) ? ESound.PaperFlip : ESound.UIClick);
        if (!_isGuideShown)
        {
            _isGuideShown = true;
            _notePrompt.text = Localization.Get("opening.prompt_guide");
            _noteTween?.Kill();
            _noteTween = DOTween.Sequence()
                .Append(_note.DOAnchorPos(NOTE_SLIDE_POSITION, NOTE_FLIP_SECONDS).SetEase(Ease.OutQuad))
                .Join(_note.DORotate(new Vector3(0f, 0f, NOTE_SLIDE_TILT), NOTE_FLIP_SECONDS))
                .AppendCallback(SendNoteBehind)
                .Append(_note.DOAnchorPos(NOTE_BACK_OFFSET, NOTE_FLIP_SECONDS).SetEase(Ease.InOutQuad))
                .Join(_note.DORotate(new Vector3(0f, 0f, NOTE_BACK_TILT), NOTE_FLIP_SECONDS));
            return;
        }

        _noteClick?.TrySetResult();
    }

    private void SendNoteBehind()
    {
        _note.SetAsFirstSibling();
        _noteText.SetActive(false);
    }

    private void Skip()
    {
        _skipSource?.Cancel();
    }

    private void FinishOpening()
    {
        Cursor.visible = true;
        AudioDirector.Instance.SetLoop(ESound.Projector, false);
        _irisTween?.Kill();
        HideIris();
        _fadeTween?.Kill();
        _fadeTween = _group.DOFade(0f, FADE_SECONDS).OnComplete(() => _layer.SetActive(false));
        _group.blocksRaycasts = false;
        _hotelView.PlayIntroCamera();
        GameFlow.Instance.FinishOpening();
    }

    private void ShowPart(GameObject part)
    {
        _group.blocksRaycasts = true;
        _countdown.SetActive(part == _countdown);
        _elevator.SetActive(part == _elevator);
        _letters.gameObject.SetActive(part == _letters.gameObject);
        _notePrompt.gameObject.SetActive(false);
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
