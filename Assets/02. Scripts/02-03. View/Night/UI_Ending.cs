using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Ending : MonoBehaviour
{
    private const int FIRST_COUNT = 5;
    private const int FOUR = 4;
    private const int PERFECT_BELIEF = 9;
    private const float COUNT_SECONDS = 0.9f;
    private const float FADE_SECONDS = 0.8f;
    private const float IRIS_SIZE = 380f;
    private const float RING_SIZE = IRIS_SIZE + 24f;
    private const float IRIS_FULL_SCALE = 5f;
    private const float IRIS_FADE_SECONDS = 0.15f;
    private const float IRIS_OPEN_SECONDS = 2.4f;
    private const float IRIS_HOLD_SECONDS = 0.8f;
    private const float BUTTON_PUNCH = 0.6f;
    private const float BUTTON_PUNCH_SECONDS = 0.6f;
    private const float AFTER_BUTTON_SECONDS = 2f;
    private const float AGAIN_BOTTOM = 50f;
    private const float AGAIN_WIDTH = 240f;
    private const float AGAIN_HEIGHT = 84f;
    private const float AGAIN_FONT_SIZE = 22f;
    private const float AGAIN_BORDER_SCALE = 1.9f;
    private const float CARD_SECONDS = 5f;
    private const float CREDITS_FADE_SECONDS = 2f;
    private const float DARK_SECONDS = 1.2f;
    private const float FLOOR_LIGHT_SECONDS = 1f;
    private const float FLOOR_F_LIGHT_SECONDS = 2f;
    private const float FLOOR_PITCH_STEP = 0.08f;
    private const float FOCUS_DISTANCE = 7f;
    private const float FOCUS_SECONDS = 2.2f;
    private const float PULL_BACK_SECONDS = 3f;
    private const float NOTE_DROP_HEIGHT = 700f;
    private const float NOTE_DROP_SECONDS = 0.8f;
    private const float NOTE_HOLD_SECONDS = 5f;
    private const float NOTE_TILT = -2f;
    private const string FOUR_LABEL = "4";
    private const string F_LABEL = "F";

    // Do, mi and sol of the digit scale make the full chord on 4.
    private static readonly List<int> CHORD_DIGITS = new List<int> { 0, 2, 4 };
    private static readonly Color LEADER_COLOR = new Color(0.55f, 0.55f, 0.52f, 1f);
    private static readonly Color FOUR_COLOR = new Color(1f, 0.82f, 0.3f);

    private readonly List<CanvasGroup> _screenGroups = new List<CanvasGroup>();
    private HotelView _hotelView;
    private CloverCloseUp _cloverCloseUp;
    private EndingDesk _endingDesk;
    private GameObject _layer;
    private CanvasGroup _group;
    private GameObject _countdown;
    private TextMeshProUGUI _number;
    private RectTransform _iris;
    private Image _ring;
    private CanvasGroup _irisGroup;
    private RectTransform _note;
    private CanvasGroup _noteGroup;
    private GameObject _card;
    private TextMeshProUGUI _cardBody;
    private GameObject _credits;
    private TextMeshProUGUI _creditsText;
    private Tween _fadeTween;
    private Sequence _irisSequence;
    private Tween _buttonTween;
    private Sequence _noteSequence;
    private CancellationTokenSource _playSource;
    private CancellationToken _destroyToken;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
        Localization.Instance.OnLanguageChanged += RefreshTexts;
    }

    private void OnDisable()
    {
        KillTweens();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }

        if (Localization.HasInstance)
        {
            UnsubscribeLanguage();
        }
    }

    private void OnDestroy()
    {
        _playSource?.Cancel();
        _playSource?.Dispose();
    }

    public void AddScreenPart(GameObject part)
    {
        CanvasGroup group = part.GetComponent<CanvasGroup>();
        if (group == null)
        {
            group = part.AddComponent<CanvasGroup>();
        }

        _screenGroups.Add(group);
    }

    public void Init(HotelView hotelView, CloverCloseUp cloverCloseUp, EndingDesk endingDesk, Sprite noteSprite)
    {
        _hotelView = hotelView;
        _cloverCloseUp = cloverCloseUp;
        _endingDesk = endingDesk;
        _destroyToken = this.GetCancellationTokenOnDestroy();

        Image blocker = UIFactory.CreatePanel(transform, "EndingLayer", UI_Opening.BLACK);
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;
        _group = _layer.AddComponent<CanvasGroup>();

        InitCountdown(_layer.transform);
        InitNote(_layer.transform, noteSprite);
        InitCard(_layer.transform);
        InitCredits(_layer.transform);
        _layer.SetActive(false);
    }

    private void InitCountdown(Transform parent)
    {
        RectTransform root = UIFactory.CreateRect(parent, "EndingCountdown");
        UIFactory.Stretch(root);
        _countdown = root.gameObject;

        _iris = UIFactory.CreateRect(root, "EndingIris");
        UIFactory.SetRect(_iris, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(IRIS_SIZE, IRIS_SIZE));
        _iris.pivot = new Vector2(0.5f, 0.5f);
        _irisGroup = _iris.gameObject.AddComponent<CanvasGroup>();
        Image circle = _iris.gameObject.AddComponent<Image>();
        circle.sprite = TempCircleSprite.Get();
        circle.raycastTarget = false;
        _iris.gameObject.AddComponent<Mask>().showMaskGraphic = false;
        RawImage view = UIFactory.CreateRect(_iris, "EndingCloverView").gameObject.AddComponent<RawImage>();
        UIFactory.Stretch(view.rectTransform);
        view.texture = _cloverCloseUp.Texture;
        view.raycastTarget = false;

        Image ring = UIFactory.CreatePanel(root, "EndingRing", LEADER_COLOR);
        _ring = ring;
        ring.sprite = TempRingSprite.Get();
        ring.raycastTarget = false;
        UIFactory.SetRect(ring.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(RING_SIZE, RING_SIZE));
        ring.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        _number = UIFactory.CreateText(root, "EndingNumber", "", 200f, TextAlignmentOptions.Center);
        _number.color = LEADER_COLOR;
        UIFactory.SetDisplayFont(_number);
    }

    private void InitNote(Transform parent, Sprite noteSprite)
    {
        _note = UI_Opening.CreateStandaloneNote(parent, "EndingNote", noteSprite, StoryLines.EndingNoteLines);
        _note.localEulerAngles = new Vector3(0f, 0f, NOTE_TILT);
        _noteGroup = _note.gameObject.AddComponent<CanvasGroup>();
        _note.gameObject.SetActive(false);
    }

    private void InitCard(Transform parent)
    {
        RectTransform card = UIFactory.CreateRect(parent, "EndingCard");
        UIFactory.Stretch(card);
        _card = card.gameObject;
        _cardBody = UIFactory.CreateText(card, "EndingBody", "", 30f, TextAlignmentOptions.Center);
    }

    private void InitCredits(Transform parent)
    {
        RectTransform panel = UIFactory.CreateRect(parent, "CreditsPanel");
        UIFactory.Stretch(panel);
        _credits = panel.gameObject;

        _creditsText = UIFactory.CreateText(panel, "CreditsText", CreditsText.GetBody(), 28f, TextAlignmentOptions.Center);
        _creditsText.margin = new Vector4(40f, 40f, 40f, 140f);

        Button again = UIFactory.CreateButton(panel, "PlayAgainButton", "", AGAIN_FONT_SIZE, () => GameFlow.Instance.ReturnToTitle());
        LocalizedText.Attach(again.GetComponentInChildren<TextMeshProUGUI>(), "ending.play_again");
        UIFactory.SetRect((RectTransform)again.transform, new Vector2(0.5f, 0f), new Vector2(0f, AGAIN_BOTTOM), new Vector2(AGAIN_WIDTH, AGAIN_HEIGHT));
        UIFactory.ScaleButtonBorder(again, AGAIN_BORDER_SCALE);
        ((RectTransform)again.transform).pivot = new Vector2(0.5f, 0f);
        _credits.SetActive(false);
    }

    private void HandleState(EGameState state)
    {
        if (state == EGameState.Ending)
        {
            _playSource?.Cancel();
            _playSource?.Dispose();
            _playSource = CancellationTokenSource.CreateLinkedTokenSource(_destroyToken);
            PlayAsync(_playSource.Token).Forget();
            return;
        }

        if (_layer.activeSelf)
        {
            _playSource?.Cancel();
            KillTweens();
            _cloverCloseUp.SetVisible(false);
            _endingDesk.Hide();
            _layer.SetActive(false);
            _hotelView.SetElevatorLabel(HotelConstants.FLOOR_COUNT, F_LABEL);
            _hotelView.SetElevatorColor(HotelConstants.FLOOR_COUNT, Color.white);
            _hotelView.ResetCamera(0f);
            SetScreenVisible(true);
        }
    }

    private async UniTaskVoid PlayAsync(CancellationToken token)
    {
        _layer.SetActive(true);
        _card.SetActive(false);
        _note.gameObject.SetActive(false);
        _credits.SetActive(false);
        _iris.gameObject.SetActive(false);
        _number.text = "";
        _group.alpha = 0f;
        _group.blocksRaycasts = true;
        _countdown.SetActive(false);
        SetScreenVisible(false);
        await PlayHotelLightsAsync(token);
        await PlayFourButtonAsync(token);
        await PlayNewspaperAsync(token);
        await PlayCountdownAsync(token);
        await PlayNoteAsync(token);

        RefreshTexts();
        _card.SetActive(true);
        await UniTask.Delay(TimeSpan.FromSeconds(CARD_SECONDS), cancellationToken: token);
        await FadeAsync(0f, token);
        _card.SetActive(false);
        _credits.SetActive(true);
        _fadeTween?.Kill();
        _fadeTween = _group.DOFade(1f, CREDITS_FADE_SECONDS);
    }

    private async UniTask PlayNoteAsync(CancellationToken token)
    {
        UI_Opening.SetNoteText(_note.GetComponentInChildren<TextMeshProUGUI>(), StoryLines.EndingNoteLines);
        _note.gameObject.SetActive(true);
        _note.anchoredPosition = new Vector2(0f, NOTE_DROP_HEIGHT);
        _noteGroup.alpha = 1f;
        AudioDirector audio = AudioDirector.Instance;
        audio.Play(audio.HasClip(ESound.PaperFlip) ? ESound.PaperFlip : ESound.UIClick);
        _noteSequence?.Kill();
        _noteSequence = DOTween.Sequence()
            .Append(_note.DOAnchorPos(Vector2.zero, NOTE_DROP_SECONDS).SetEase(Ease.OutBack))
            .AppendInterval(NOTE_HOLD_SECONDS)
            .Append(_noteGroup.DOFade(0f, FADE_SECONDS));
        await UniTask.Delay(TimeSpan.FromSeconds(NOTE_DROP_SECONDS + NOTE_HOLD_SECONDS + FADE_SECONDS), cancellationToken: token);
        _note.gameObject.SetActive(false);
    }

    private async UniTask PlayFourButtonAsync(CancellationToken token)
    {
        AudioDirector.Instance.Play(ESound.PlateRemove);
        await UniTask.Delay(TimeSpan.FromSeconds(BUTTON_PUNCH_SECONDS), cancellationToken: token);
        _hotelView.SetElevatorLabel(HotelConstants.FLOOR_COUNT, FOUR_LABEL);
        _hotelView.SetElevatorColor(HotelConstants.FLOOR_COUNT, FOUR_COLOR);
        _hotelView.ShineFourSpot();
        Transform button = _hotelView.GetElevatorButton(HotelConstants.FLOOR_COUNT);
        button.localScale = Vector3.one;
        _buttonTween?.Kill();
        _buttonTween = button.DOPunchScale(Vector3.one * BUTTON_PUNCH, BUTTON_PUNCH_SECONDS, 4);
        AudioDirector.Instance.Play(ESound.ElevatorDing);
        await UniTask.Delay(TimeSpan.FromSeconds(AFTER_BUTTON_SECONDS), cancellationToken: token);
        _hotelView.ResetCamera(PULL_BACK_SECONDS);
        AudioDirector.Instance.Play(ESound.Jackpot);
        await UniTask.Delay(TimeSpan.FromSeconds(PULL_BACK_SECONDS), cancellationToken: token);
    }

    private async UniTask PlayNewspaperAsync(CancellationToken token)
    {
        await FadeAsync(1f, token);
        UniTask desk = _endingDesk.PlayAsync(token);
        await FadeAsync(0f, token);
        await desk;
        await FadeAsync(1f, token);
        _endingDesk.Hide();
    }

    private async UniTask PlayCountdownAsync(CancellationToken token)
    {
        _countdown.SetActive(true);
        for (int count = FIRST_COUNT; count >= 1; count--)
        {
            _number.text = count.ToString();
            if (count == FOUR)
            {
                await PlayFourAsync(token);
                continue;
            }

            AudioDirector.Instance.PlayDigit(count, PERFECT_BELIEF);
            await UniTask.Delay(TimeSpan.FromSeconds(COUNT_SECONDS), cancellationToken: token);
        }

        _number.text = "";
        _countdown.SetActive(false);
    }

    private async UniTask PlayHotelLightsAsync(CancellationToken token)
    {
        _hotelView.SetNightMode(true);
        await UniTask.Delay(TimeSpan.FromSeconds(DARK_SECONDS), cancellationToken: token);
        for (int floor = 1; floor <= HotelConstants.FLOOR_COUNT; floor++)
        {
            bool isFloorF = floor == HotelConstants.FLOOR_COUNT;
            _hotelView.CelebrateFloor(floor);
            AudioDirector.Instance.Play(isFloorF ? ESound.Jackpot : ESound.Lucky, 1f + floor * FLOOR_PITCH_STEP, 0.6f);
            await UniTask.Delay(TimeSpan.FromSeconds(isFloorF ? FLOOR_F_LIGHT_SECONDS : FLOOR_LIGHT_SECONDS), cancellationToken: token);
        }

        _hotelView.FocusCamera(_hotelView.GetElevatorButton(HotelConstants.FLOOR_COUNT), FOCUS_DISTANCE, FOCUS_SECONDS);
        await UniTask.Delay(TimeSpan.FromSeconds(FOCUS_SECONDS), cancellationToken: token);
    }

    private async UniTask PlayFourAsync(CancellationToken token)
    {
        foreach (int digit in CHORD_DIGITS)
        {
            AudioDirector.Instance.PlayDigit(digit, PERFECT_BELIEF);
        }

        _iris.gameObject.SetActive(true);
        _iris.localScale = Vector3.one;
        _irisGroup.alpha = 0f;
        _cloverCloseUp.SetRisingShot(true);
        _cloverCloseUp.SetZoom(0f);
        _cloverCloseUp.SetVisible(true);
        _irisSequence?.Kill();
        _irisSequence = DOTween.Sequence()
            .Append(_irisGroup.DOFade(1f, IRIS_FADE_SECONDS))
            .Append(_iris.DOScale(IRIS_FULL_SCALE, IRIS_OPEN_SECONDS).SetEase(Ease.InOutSine))
            .Join(_ring.DOFade(0f, IRIS_FADE_SECONDS))
            .Join(DOTween.To(() => 0f, _cloverCloseUp.SetZoom, 1f, IRIS_OPEN_SECONDS).SetEase(Ease.InOutSine))
            .AppendInterval(IRIS_HOLD_SECONDS)
            .Append(_irisGroup.DOFade(0f, FADE_SECONDS));
        float total = IRIS_FADE_SECONDS + IRIS_OPEN_SECONDS + IRIS_HOLD_SECONDS + FADE_SECONDS;
        await UniTask.Delay(TimeSpan.FromSeconds(total), cancellationToken: token);
        _iris.gameObject.SetActive(false);
        _cloverCloseUp.SetVisible(false);
        _cloverCloseUp.SetRisingShot(false);
        _cloverCloseUp.SetZoom(0f);
        _ring.color = LEADER_COLOR;
    }

    private async UniTask FadeAsync(float alpha, CancellationToken token)
    {
        _fadeTween?.Kill();
        _fadeTween = _group.DOFade(alpha, FADE_SECONDS);
        await UniTask.Delay(TimeSpan.FromSeconds(FADE_SECONDS), cancellationToken: token);
    }

    private void SetScreenVisible(bool isVisible)
    {
        foreach (CanvasGroup group in _screenGroups)
        {
            group.alpha = isVisible ? 1f : 0f;
            group.blocksRaycasts = isVisible;
            group.interactable = isVisible;
        }
    }

    private void KillTweens()
    {
        _fadeTween?.Kill();
        _irisSequence?.Kill();
        _buttonTween?.Kill();
        _noteSequence?.Kill();
    }

    private void RefreshTexts()
    {
        GameFlow flow = GameFlow.Instance;
        _cardBody.text = $"<i>{Localization.Get("ending.line")}</i>\n\n<size=80%>{Localization.Format("ending.stats", flow.Belief, flow.Suspensions)}</size>";
        _creditsText.text = CreditsText.GetBody();
    }

    private void UnsubscribeLanguage()
    {
        Localization.Instance.OnLanguageChanged -= RefreshTexts;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
