using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_StoryHint : MonoBehaviour
{
    private const int TUTORIAL_NIGHT = 1;
    private const float LINE_SECONDS = 5f;
    private const float PULSE_SCALE = 1.08f;
    private const float PULSE_SECONDS = 0.45f;

    // Fits inside the hotel roof. The scroll ends are fixed sprite borders.
    private const float BANNER_WIDTH = 700f;
    private const float BANNER_HEIGHT = 116f;
    private const float BANNER_TOP = -30f;
    private const float BANNER_X = -40f;
    private const float BANNER_TEXT_BOTTOM = 0.3f;
    private const float BANNER_TEXT_SIDE = 118f;
    private const float BANNER_TEXT_SHIFT = 10f;
    private const float HINT_FONT_MIN = 14f;
    private const float HINT_FONT_MAX = 21f;
    private const float WARNING_SECONDS = 2.6f;
    private const string WARNING_COLOR_TAG = "<color=#A8321E>";

    private static readonly Color BANNER_COLOR = new Color(0.96f, 0.91f, 0.78f, 0.96f);
    private static readonly Color INK_COLOR = new Color(0.22f, 0.14f, 0.08f, 1f);

    private UI_FrontDesk _frontDesk;
    private UI_Hud _hud;
    private GameObject _banner;
    private TextMeshProUGUI _text;
    private RectTransform _pulseTarget;
    private Tween _pulseTween;
    private int _lineVersion;
    private int _warningVersion;
    private string _shownText = "";
    private CancellationToken _destroyToken;

    private void OnEnable()
    {
        GameFlow.Instance.OnNightStarted += ShowNightLine;
        GameFlow.Instance.OnHotelChanged += RefreshTutorial;
        GameFlow.Instance.OnStateChanged += HandleState;
        Localization.Instance.OnLanguageChanged += RefreshLanguage;
    }

    private void OnDisable()
    {
        _pulseTween?.Kill();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }

        if (Localization.HasInstance)
        {
            UnsubscribeLanguage();
        }
    }

    public void Init(UI_FrontDesk frontDesk, UI_Hud hud, Sprite bannerSprite)
    {
        _frontDesk = frontDesk;
        _hud = hud;
        _hud.OnMessageOverride = TryShowWarning;
        _destroyToken = this.GetCancellationTokenOnDestroy();
        Image banner = UIFactory.CreatePanel(transform, "HintBanner", BANNER_COLOR);
        UIFactory.SetRect(banner.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -64f), new Vector2(720f, 68f));
        banner.raycastTarget = false;
        if (bannerSprite != null)
        {
            banner.sprite = bannerSprite;
            banner.type = Image.Type.Sliced;
            banner.pixelsPerUnitMultiplier = bannerSprite.rect.height / BANNER_HEIGHT;
            banner.color = Color.white;
            banner.rectTransform.sizeDelta = new Vector2(BANNER_WIDTH, BANNER_HEIGHT);
            banner.rectTransform.anchoredPosition = new Vector2(BANNER_X, BANNER_TOP);
        }
        _banner = banner.gameObject;
        _text = UIFactory.CreateText(banner.transform, "HintText", "", 22f, TextAlignmentOptions.Center);
        _text.margin = new Vector4(14f, 6f, 14f, 6f);
        if (bannerSprite != null)
        {
            _text.rectTransform.anchorMin = new Vector2(0f, BANNER_TEXT_BOTTOM);
            _text.margin = new Vector4(BANNER_TEXT_SIDE - BANNER_TEXT_SHIFT, 12f, BANNER_TEXT_SIDE + BANNER_TEXT_SHIFT, 2f);
        }
        _text.enableAutoSizing = true;
        _text.fontSizeMin = HINT_FONT_MIN;
        _text.fontSizeMax = HINT_FONT_MAX;
        _text.color = INK_COLOR;
        _banner.SetActive(false);
    }

    private void ShowNightLine()
    {
        GameFlow flow = GameFlow.Instance;
        if (flow.Night.Id == TUTORIAL_NIGHT)
        {
            return;
        }

        string line = StoryLines.GetNightStartLine(flow.Night.Id);
        SetPulseTarget(null);
        ShowNightLinesAsync(++_lineVersion, flow.State.StartingComplaints, line).Forget();
    }

    // Yesterday's complaints come first, then the night's story line.
    private async UniTaskVoid ShowNightLinesAsync(int version, int complaints, string line)
    {
        if (complaints > 0)
        {
            SetPulseTarget(_hud.GoalsPanel);
            ShowText($"<b>{WARNING_COLOR_TAG}{Localization.Format("story.complaints", complaints)}</color></b>");
            await UniTask.Delay(TimeSpan.FromSeconds(LINE_SECONDS), cancellationToken: _destroyToken);
            if (version != _lineVersion)
            {
                return;
            }

            SetPulseTarget(null);
        }

        if (string.IsNullOrEmpty(line))
        {
            _banner.SetActive(false);
            return;
        }

        ShowText($"<b><size=86%>{line.Replace(". ", ".\n")}</size></b>");
        await UniTask.Delay(TimeSpan.FromSeconds(LINE_SECONDS), cancellationToken: _destroyToken);
        if (version == _lineVersion)
        {
            _banner.SetActive(false);
        }
    }

    private void RefreshTutorial()
    {
        GameFlow flow = GameFlow.Instance;
        if (flow.Night.Id != TUTORIAL_NIGHT || flow.CurrentState == EGameState.NightReveal || flow.CurrentState == EGameState.NightResult)
        {
            return;
        }

        _lineVersion++;
        HotelState state = flow.State;
        // A scared guest is the most urgent lesson: it means a complaint tomorrow.
        if (NightResolver.Evaluate(state).ScaredCount > 0)
        {
            ShowHint(StoryLines.HintScared, StoryLines.HintScaredDetail, _hud.GoalsPanel);
            return;
        }

        if (state.IsAllCheckedIn)
        {
            ShowHint(StoryLines.HintClose, StoryLines.HintCloseDetail, _hud.CloseButton);
            return;
        }

        int guest = state.NextGuestIndex;
        if (guest == 0)
        {
            ShowHint(StoryLines.HintDrag, StoryLines.HintDragDetail, _frontDesk.CurrentCard);
            return;
        }

        if (!HasLuckyRoom(flow, guest))
        {
            ShowHint(StoryLines.HintPlate, StoryLines.HintPlateDetail, _hud.ScrewPanel);
            return;
        }

        ShowHint(StoryLines.HintDark, StoryLines.HintDarkDetail, _frontDesk.CurrentCard);
    }

    private void HandleState(EGameState state)
    {
        if (state == EGameState.Planning)
        {
            RefreshTutorial();
            return;
        }

        SetPulseTarget(null);
        if (state != EGameState.Opening)
        {
            _banner.SetActive(false);
        }
    }

    private static bool HasLuckyRoom(GameFlow flow, int guest)
    {
        int luckyStars = GuestScorer.GetStars(EStayResult.Lucky);
        for (int i = 0; i < flow.State.Rooms.Count; i++)
        {
            if (!flow.State.IsOccupied(i) && flow.GetPreviewStars(guest, i) >= luckyStars)
            {
                return true;
            }
        }

        return false;
    }

    private void ShowHint(string line, string detail, RectTransform target)
    {
        string text = string.IsNullOrEmpty(detail) ? $"<b>{line}</b>" : $"<b>{line}</b>\n<size=85%>{detail}</size>";
        ShowText(text);
        SetPulseTarget(target);
    }

    private void ShowText(string text)
    {
        _shownText = text;
        _warningVersion++;
        _text.text = text;
        _banner.SetActive(true);
    }

    private void SetPulseTarget(RectTransform target)
    {
        if (_pulseTarget == target)
        {
            return;
        }

        _pulseTween?.Kill();
        if (_pulseTarget != null)
        {
            _pulseTarget.localScale = Vector3.one;
        }

        _pulseTarget = target;
        if (target != null)
        {
            _pulseTween = target.DOScale(PULSE_SCALE, PULSE_SECONDS).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine);
        }
    }

    private bool TryShowWarning(string text)
    {
        if (!_banner.activeSelf)
        {
            return false;
        }

        int version = ++_warningVersion;
        _text.text = $"<b>{WARNING_COLOR_TAG}{text}</color></b>";
        RestoreTextAsync(version).Forget();
        return true;
    }

    private async UniTaskVoid RestoreTextAsync(int version)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(WARNING_SECONDS), cancellationToken: _destroyToken);
        if (version == _warningVersion)
        {
            _text.text = _shownText;
        }
    }

    private void RefreshLanguage()
    {
        if (GameFlow.Instance.Night.Id == TUTORIAL_NIGHT)
        {
            RefreshTutorial();
            return;
        }

        _banner.SetActive(false);
    }

    private void UnsubscribeLanguage()
    {
        Localization.Instance.OnLanguageChanged -= RefreshLanguage;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnNightStarted -= ShowNightLine;
        GameFlow.Instance.OnHotelChanged -= RefreshTutorial;
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
