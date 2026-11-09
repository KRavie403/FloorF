using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Title : MonoBehaviour
{
    private const float FADE_SECONDS = 0.6f;
    private const float TITLE_ASPECT = 1376f / 768f;
    private const float LOGO_WIDTH = 336f;
    private const float PROMPT_PULSE_SECONDS = 1.1f;
    private const float PROMPT_MIN_ALPHA = 0.55f;
    private const float HOVER_SECONDS = 0.25f;
    private const float HOVER_ALPHA = 0.22f;
    private const float DOOR_LIGHT_SECONDS = 0.35f;
    private const float DOOR_LIGHT_SIZE = 260f;
    private const float START_DELAY_SECONDS = 0.6f;
    private const float PROMPT_BOTTOM = 36f;
    private const string PROMPT_TEXT = "—   Click the hotel to open   —";

    private static readonly Color PROMPT_SHADE_COLOR = new Color(0f, 0f, 0f, 0.75f);
    private static readonly Color TITLE_COLOR = new Color(1f, 0.93f, 0.75f);
    private static readonly Color WINDOW_GLOW_COLOR = new Color(1f, 0.78f, 0.38f, 0f);
    private static readonly Color DOOR_LIGHT_COLOR = new Color(1f, 0.85f, 0.5f, 0f);
    private static readonly Vector2 HOTEL_MIN = new Vector2(0.4f, 0.02f);
    private static readonly Vector2 HOTEL_MAX = new Vector2(0.98f, 0.93f);
    private static readonly Vector2 DOOR_POSITION = new Vector2(0.635f, 0.14f);

    private GameObject _layer;
    private CanvasGroup _group;
    private TextMeshProUGUI _prompt;
    private Image _windowGlow;
    private Image _doorLight;
    private Tween _fadeTween;
    private Tween _promptTween;
    private Tween _hoverTween;
    private Tween _doorTween;
    private bool _isStarting;
    private CancellationToken _destroyToken;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
    }

    private void OnDisable()
    {
        _fadeTween?.Kill();
        _promptTween?.Kill();
        _hoverTween?.Kill();
        _doorTween?.Kill();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init(Sprite titleSprite, Sprite logoSprite)
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();
        Image blocker = UIFactory.CreatePanel(transform, "TitleLayer", UI_Opening.BLACK);
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;
        _group = _layer.AddComponent<CanvasGroup>();

        Image background = UIFactory.CreatePanel(_layer.transform, "TitleBackground", Color.white);
        UIFactory.Stretch(background.rectTransform);
        background.sprite = titleSprite;
        background.raycastTarget = false;
        AspectRatioFitter fitter = background.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = TITLE_ASPECT;
        InitHotelButton(background.rectTransform);

        RectTransform content = UIFactory.CreateRect(_layer.transform, "TitleContent");
        UIFactory.Stretch(content);

        float logoHeight = 140f;
        if (logoSprite != null)
        {
            logoHeight = LOGO_WIDTH * logoSprite.rect.height / logoSprite.rect.width;
            Image logo = UIFactory.CreatePanel(content, "TitleLogo", Color.white);
            logo.sprite = logoSprite;
            logo.preserveAspect = true;
            logo.raycastTarget = false;
            UIFactory.SetRect(logo.rectTransform, new Vector2(0f, 1f), new Vector2(70f, -40f), new Vector2(LOGO_WIDTH, logoHeight));
        }
        else
        {
            TextMeshProUGUI title = UIFactory.CreateText(content, "TitleText", "Floor F", 110f, TextAlignmentOptions.Left);
            UIFactory.SetRect(title.rectTransform, new Vector2(0f, 1f), new Vector2(90f, -40f), new Vector2(700f, logoHeight));
            UIFactory.SetDisplayFont(title);
            title.color = TITLE_COLOR;
        }

        float subtitleY = -40f - logoHeight - 10f;
        TextMeshProUGUI subtitle = UIFactory.CreateText(content, "SubtitleText", "A grand hotel with no fourth floor.", 24f, TextAlignmentOptions.Left);
        UIFactory.SetRect(subtitle.rectTransform, new Vector2(0f, 1f), new Vector2(96f, subtitleY), new Vector2(700f, 50f));
        subtitle.fontStyle = FontStyles.Italic;
        subtitle.color = TITLE_COLOR;

        Image promptShade = UIFactory.CreatePanel(content, "TitlePromptShade", PROMPT_SHADE_COLOR);
        promptShade.sprite = TempGlowSprite.Get();
        promptShade.raycastTarget = false;
        UIFactory.SetRect(promptShade.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, PROMPT_BOTTOM - 28f), new Vector2(820f, 100f));
        promptShade.rectTransform.pivot = new Vector2(0.5f, 0f);

        _prompt = UIFactory.CreateText(content, "TitlePrompt", PROMPT_TEXT, 24f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_prompt.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, PROMPT_BOTTOM), new Vector2(700f, 44f));
        _prompt.rectTransform.pivot = new Vector2(0.5f, 0f);
        _prompt.color = TITLE_COLOR;
        _prompt.fontStyle = FontStyles.Bold;
    }

    private void InitHotelButton(RectTransform background)
    {
        _windowGlow = UIFactory.CreatePanel(background, "HotelWindowGlow", WINDOW_GLOW_COLOR);
        _windowGlow.sprite = TempGlowSprite.Get();
        _windowGlow.raycastTarget = false;
        SetImageRect(_windowGlow.rectTransform, HOTEL_MIN, HOTEL_MAX);

        _doorLight = UIFactory.CreatePanel(background, "HotelDoorLight", DOOR_LIGHT_COLOR);
        _doorLight.sprite = TempGlowSprite.Get();
        _doorLight.raycastTarget = false;
        UIFactory.SetRect(_doorLight.rectTransform, DOOR_POSITION, Vector2.zero, new Vector2(DOOR_LIGHT_SIZE, DOOR_LIGHT_SIZE));
        _doorLight.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        Image hitArea = UIFactory.CreatePanel(background, "HotelButton", Color.clear);
        SetImageRect(hitArea.rectTransform, HOTEL_MIN, HOTEL_MAX);
        Button button = hitArea.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(StartGame);
        EventTrigger trigger = hitArea.gameObject.AddComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerEnter, () => FadeWindows(HOVER_ALPHA));
        AddTrigger(trigger, EventTriggerType.PointerExit, () => FadeWindows(0f));
    }

    private static void SetImageRect(RectTransform rect, Vector2 min, Vector2 max)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action action)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private void HandleState(EGameState state)
    {
        _fadeTween?.Kill();
        if (state == EGameState.Title)
        {
            _isStarting = false;
            _layer.SetActive(true);
            _group.alpha = 1f;
            _group.blocksRaycasts = true;
            _windowGlow.color = WINDOW_GLOW_COLOR;
            _doorLight.color = DOOR_LIGHT_COLOR;
            StartPromptPulse();
            return;
        }

        if (_layer.activeSelf)
        {
            _group.blocksRaycasts = false;
            _fadeTween = _group.DOFade(0f, FADE_SECONDS).OnComplete(() => _layer.SetActive(false));
        }
    }

    private void StartPromptPulse()
    {
        _promptTween?.Kill();
        _prompt.alpha = 1f;
        _promptTween = _prompt.DOFade(PROMPT_MIN_ALPHA, PROMPT_PULSE_SECONDS).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void FadeWindows(float alpha)
    {
        if (_isStarting)
        {
            return;
        }

        _hoverTween?.Kill();
        _hoverTween = _windowGlow.DOFade(alpha, HOVER_SECONDS);
    }

    private void StartGame()
    {
        if (_isStarting)
        {
            return;
        }

        _isStarting = true;
        StartGameAsync(_destroyToken).Forget();
    }

    private async UniTaskVoid StartGameAsync(CancellationToken token)
    {
        _promptTween?.Kill();
        _doorTween?.Kill();
        AudioDirector.Instance.Play(ESound.DoorCreak);
        _doorTween = _doorLight.DOFade(1f, DOOR_LIGHT_SECONDS);
        await UniTask.Delay(TimeSpan.FromSeconds(START_DELAY_SECONDS), cancellationToken: token);
        GameFlow.Instance.StartOpening();
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
