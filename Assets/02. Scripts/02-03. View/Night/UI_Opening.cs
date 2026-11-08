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
    private const float IRIS_SIZE = 320f;
    private const float IRIS_FADE_SECONDS = 0.12f;
    private const float IRIS_HOLD_SECONDS = 0.5f;
    private const float FLOOR_BUTTON_SIZE = 76f;
    private const float FLOOR_BUTTON_GAP = 14f;
    private const float FLICKER_SECONDS = 0.08f;
    private const int FLICKER_LOOPS = 10;
    private const float F_WAIT_SECONDS = 1.4f;
    private const float NOTE_WIDTH = 640f;
    private const float NOTE_ASPECT = 591f / 762f;
    private const float NOTE_DROP_HEIGHT = 700f;
    private const float NOTE_DROP_SECONDS = 0.8f;
    private const float FADE_SECONDS = 0.7f;
    private const string F_LABEL = "F";

    public static readonly Color BLACK = new Color(0.03f, 0.03f, 0.04f, 1f);
    private static readonly Color LEADER_COLOR = new Color(0.55f, 0.55f, 0.52f, 1f);
    private static readonly Color PANEL_COLOR = new Color(0.45f, 0.36f, 0.2f, 1f);
    private static readonly Color FLOOR_COLOR = new Color(0.86f, 0.78f, 0.58f, 1f);
    private static readonly Color FLOOR_LIT_COLOR = new Color(1f, 0.85f, 0.35f, 1f);
    private static readonly Color F_DARK_COLOR = new Color(0.35f, 0.12f, 0.1f, 1f);
    private static readonly Color INK_COLOR = new Color(0.22f, 0.14f, 0.08f, 1f);
    private static readonly Color CAPTION_COLOR = new Color(1f, 0.92f, 0.7f, 1f);

    private readonly List<Image> _floorImages = new List<Image>();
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
    private RectTransform _note;
    private TextMeshProUGUI _notePrompt;
    private UniTaskCompletionSource _floorChoice;
    private UniTaskCompletionSource _noteClick;
    private CancellationTokenSource _skipSource;
    private Tween _numberTween;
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
        _irisTween?.Kill();
        _flickerTween?.Kill();
        _noteTween?.Kill();
        _fadeTween?.Kill();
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

    public void Init(HotelView hotelView, Sprite noteSprite, CloverCloseUp cloverCloseUp)
    {
        _hotelView = hotelView;
        _cloverCloseUp = cloverCloseUp;
        _destroyToken = this.GetCancellationTokenOnDestroy();
        Image blocker = UIFactory.CreatePanel(transform, "OpeningBlocker", BLACK);
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;
        _group = _layer.AddComponent<CanvasGroup>();

        InitCountdown(blocker.transform);
        InitElevator(blocker.transform);
        InitNote(blocker.transform, noteSprite);

        Button skip = UIFactory.CreateButton(blocker.transform, "SkipButton", "Skip >", 20f, Skip);
        UIFactory.SetRect((RectTransform)skip.transform, new Vector2(1f, 0f), new Vector2(-16f, 16f), new Vector2(110f, 40f));
        ShowPart(_countdown);
    }

    private void InitCountdown(Transform parent)
    {
        RectTransform root = UIFactory.CreateRect(parent, "Countdown");
        UIFactory.Stretch(root);
        _countdown = root.gameObject;
        CreateLine(root, "LeaderLineH", new Vector2(900f, 3f));
        CreateLine(root, "LeaderLineV", new Vector2(3f, 600f));
        _number = UIFactory.CreateText(root, "CountdownNumber", "", 260f, TextAlignmentOptions.Center);
        _number.color = LEADER_COLOR;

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

    private void InitElevator(Transform parent)
    {
        RectTransform root = UIFactory.CreateRect(parent, "ElevatorPanel");
        UIFactory.Stretch(root);
        _elevator = root.gameObject;

        TextMeshProUGUI question = UIFactory.CreateText(root, "WhichFloorText", "Which floor?", 40f, TextAlignmentOptions.Center);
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
            image.color = FLOOR_COLOR;
            button.GetComponentInChildren<TextMeshProUGUI>().color = INK_COLOR;
            _floorImages.Add(image);
        }

        _caption = UIFactory.CreateText(root, "FloorCaption", "", 26f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_caption.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -250f), new Vector2(800f, 50f));
        _caption.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        _caption.color = CAPTION_COLOR;
    }

    private void InitNote(Transform parent, Sprite noteSprite)
    {
        Image note = UIFactory.CreatePanel(parent, "GrandmaNote", Color.white);
        note.sprite = noteSprite;
        _note = note.rectTransform;
        UIFactory.SetRect(_note, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(NOTE_WIDTH, NOTE_WIDTH * NOTE_ASPECT));
        _note.pivot = new Vector2(0.5f, 0.5f);
        Button noteButton = note.gameObject.AddComponent<Button>();
        noteButton.transition = Selectable.Transition.None;
        noteButton.onClick.AddListener(ClickNote);

        string text = $"{StoryLines.NOTE_REQUEST}\n\n{StoryLines.NOTE_BACKGROUND}\n\n<align=right>{StoryLines.NOTE_SIGNATURE}</align>";
        TextMeshProUGUI body = UIFactory.CreateText(_note, "NoteText", text, 26f, TextAlignmentOptions.Center);
        body.margin = new Vector4(150f, 175f, 80f, 45f);
        body.enableAutoSizing = true;
        body.fontSizeMin = 14f;
        body.fontSizeMax = 26f;
        body.fontStyle = FontStyles.Italic;
        body.color = INK_COLOR;

        _notePrompt = UIFactory.CreateText(parent, "NotePrompt", "Click the note to open the hotel", 22f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_notePrompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 30f), new Vector2(600f, 40f));
        _notePrompt.color = CAPTION_COLOR;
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
            AudioDirector.Instance.SetLoop(ESound.Projector, true);
            await PlayCountdownAsync(token);
            AudioDirector.Instance.SetLoop(ESound.Projector, false);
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
            image.color = FLOOR_COLOR;
        }

        _floorChoice = new UniTaskCompletionSource();
        await _floorChoice.Task.AttachExternalCancellation(token);
        await UniTask.Delay(TimeSpan.FromSeconds(F_WAIT_SECONDS), cancellationToken: token);
    }

    private async UniTask PlayNoteAsync(CancellationToken token)
    {
        ShowPart(_note.gameObject);
        _notePrompt.gameObject.SetActive(true);
        _note.anchoredPosition = new Vector2(0f, NOTE_DROP_HEIGHT);
        _noteTween?.Kill();
        _noteTween = _note.DOAnchorPos(Vector2.zero, NOTE_DROP_SECONDS).SetEase(Ease.OutBack);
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
            _caption.text = $"Ding. Floor {floor}. Rooms {floor}01 to {floor}04. All quiet.";
            return;
        }

        _caption.text = "The lights flicker. The F door won't open.";
        AudioDirector.Instance.Play(ESound.Scared);
        _flickerTween?.Kill();
        image.color = FLOOR_COLOR;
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
        AudioDirector.Instance.Play(ESound.UIClick);
        _noteClick?.TrySetResult();
    }

    private void Skip()
    {
        _skipSource?.Cancel();
    }

    private void FinishOpening()
    {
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
        _note.gameObject.SetActive(part == _note.gameObject);
        _notePrompt.gameObject.SetActive(false);
    }

    private static void CreateLine(Transform parent, string name, Vector2 size)
    {
        Image line = UIFactory.CreatePanel(parent, name, LEADER_COLOR);
        UIFactory.SetRect(line.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, size);
        line.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        line.raycastTarget = false;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
