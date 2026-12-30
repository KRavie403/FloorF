using System;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Hud : MonoBehaviour
{
    public Func<string, bool> OnMessageOverride;

    private const float MESSAGE_SECONDS = 2.4f;
    private const float NEWSPAPER_WIDTH = 190f;
    private const float NEWSPAPER_ASPECT = 977f / 939f;
    private const float NEWSPAPER_TILT = 3f;
    private const float HEADLINE_TILT = 7f;

    private const float BOARD_SLICE_SCALE = 3.4f;
    private const float GOALS_FONT_SIZE = 18f;
    private const float GOALS_KOREAN_FONT_SIZE = 14.5f;
    private const float GOALS_KOREAN_RAISE = 5f;
    private const string GIFT_KOREAN_OFFSET = "<voffset=0.35em>";

    private static readonly Color GOOD_COLOR = new Color(0.6f, 0.95f, 0.5f);
    private static readonly Color BAD_COLOR = new Color(1f, 0.5f, 0.42f);
    private static readonly Color INK_COLOR = new Color(0.16f, 0.11f, 0.07f);
    private static readonly Color MESSAGE_BACKING_COLOR = new Color(0.07f, 0.05f, 0.04f, 0.88f);
    private static readonly Vector2 HEADLINE_MIN = new Vector2(0.11f, 0.53f);
    private static readonly Vector2 HEADLINE_MAX = new Vector2(0.89f, 0.79f);
    private const float HEADLINE_SPLIT = 0.48f;
    private const float HEADLINE_TITLE_TOP = 0.86f;
    private const float HEADLINE_LINE_BOTTOM = 0.12f;
    private const float RESTART_BORDER_SCALE = 1.5f;
    private const float BELL_SIZE = 86f;
    private const float BELL_X = -230f;
    private const float BELL_Y = 96f;
    private const float BELL_WIGGLE_ANGLE = 6f;
    private const float BELL_WIGGLE_SECONDS = 0.5f;
    private const float BELL_RING_SECONDS = 0.35f;
    private const float MESSAGE_TOP = -12f;
    private const float MESSAGE_WIDTH = 760f;
    private const float MESSAGE_HEIGHT = 44f;
    private const float MESSAGE_PADDING = 24f;
    private const float MESSAGE_FONT_MAX = 22f;
    private const float SCREW_ICON_SIZE = 44f;
    private const float SCREW_ICON_INSET_X = 26f;
    private const float SCREW_ICON_INSET_Y = 16f;
    private const float SCREW_ICON_TILT = 15f;

    private readonly StringBuilder _builder = new StringBuilder();
    private TextMeshProUGUI _newspaper;
    private TextMeshProUGUI _newspaperLine;
    private TextMeshProUGUI _goals;
    private Vector4 _goalsMargin;
    private TextMeshProUGUI _screws;
    private RectTransform _screwPanel;
    private TextMeshProUGUI _message;
    private Image _messageBacking;
    private Button _restart;
    private Button _close;
    private Tween _bellTween;
    private bool _isBell;
    private GameObject _closeCaption;
    private int _messageVersion;
    private CancellationToken _destroyToken;

    public RectTransform ScrewPanel => _screwPanel;
    public RectTransform CloseButton => (RectTransform)_close.transform;
    public RectTransform MessageRoot => _messageBacking.rectTransform;
    public RectTransform GoalsPanel => (RectTransform)_goals.transform.parent;

    private void OnEnable()
    {
        GameFlow.Instance.OnHotelChanged += RefreshHud;
        GameFlow.Instance.OnStateChanged += RefreshState;
        Localization.Instance.OnLanguageChanged += RefreshHud;
        GameFlow.Instance.OnMessage += ShowMessage;
    }

    private void OnDisable()
    {
        _bellTween?.Kill();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }

        if (Localization.HasInstance)
        {
            UnsubscribeLanguage();
        }
    }

    public void Init(Sprite newspaperSprite, Sprite boardSprite, Sprite deskBellSprite, Texture2D screwdriverIcon)
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();

        Image paper = UIFactory.CreatePanel(transform, "Newspaper", Color.white);
        paper.sprite = newspaperSprite;
        paper.preserveAspect = true;
        UIFactory.SetRect(paper.rectTransform, new Vector2(0f, 1f), new Vector2(10f, -8f), new Vector2(NEWSPAPER_WIDTH, NEWSPAPER_WIDTH * NEWSPAPER_ASPECT));
        paper.rectTransform.localEulerAngles = new Vector3(0f, 0f, NEWSPAPER_TILT);
        RectTransform headline = UIFactory.CreateRect(paper.transform, "Headline");
        headline.anchorMin = HEADLINE_MIN;
        headline.anchorMax = HEADLINE_MAX;
        headline.offsetMin = Vector2.zero;
        headline.offsetMax = Vector2.zero;
        headline.localEulerAngles = new Vector3(0f, 0f, HEADLINE_TILT);
        _newspaper = CreateHeadlineText(headline, "HeadlineText", new Vector2(0f, HEADLINE_SPLIT), new Vector2(1f, HEADLINE_TITLE_TOP), 17f);
        UIFactory.SetDisplayFont(_newspaper);
        _newspaperLine = CreateHeadlineText(headline, "HeadlineLineText", new Vector2(0f, HEADLINE_LINE_BOTTOM), new Vector2(1f, HEADLINE_SPLIT + 0.04f), 11f);
        _newspaperLine.fontStyle = FontStyles.Bold | FontStyles.Italic;

        Image goals = UIFactory.CreatePanel(transform, "Goals", UIFactory.PANEL_COLOR);
        UIFactory.SetRect(goals.rectTransform, new Vector2(1f, 1f), new Vector2(-74f, -10f), new Vector2(236f, 108f));
        _goals = UIFactory.CreateText(goals.transform, "GoalsText", "", 20f, TextAlignmentOptions.Left);
        _goals.margin = new Vector4(10f, 8f, 10f, 8f);
        if (boardSprite != null)
        {
            goals.sprite = boardSprite;
            goals.type = Image.Type.Sliced;
            goals.pixelsPerUnitMultiplier = BOARD_SLICE_SCALE;
            goals.color = Color.white;
            _goals.margin = new Vector4(34f, 18f, 30f, 18f);
            _goals.color = UIFactory.CREAM_COLOR;
            _goals.enableAutoSizing = true;
            _goals.fontSizeMin = 12f;
            _goals.fontSizeMax = GOALS_FONT_SIZE;
        }
        else if (UIFactory.SetPanelSkin(goals))
        {
            _goals.margin = new Vector4(34f, 32f, 30f, 14f);
            _goals.color = UIFactory.INK_COLOR;
            _goals.enableAutoSizing = true;
            _goals.fontSizeMin = 12f;
            _goals.fontSizeMax = GOALS_FONT_SIZE;
        }

        Image screws = UIFactory.CreatePanel(transform, "Screwdrivers", UIFactory.PANEL_COLOR);
        UIFactory.SetRect(screws.rectTransform, new Vector2(1f, 0.5f), new Vector2(-12f, 40f), new Vector2(170f, 64f));
        _screwPanel = screws.rectTransform;
        _goalsMargin = _goals.margin;
        _screws = UIFactory.CreateText(screws.transform, "ScrewdriversText", "", 20f, TextAlignmentOptions.Center);
        if (UIFactory.SetPanelSkin(screws))
        {
            screws.rectTransform.sizeDelta = new Vector2(190f, 110f);
            _screws.margin = new Vector4(26f, 22f, 26f, 24f);
            _screws.lineSpacing = -12f;
            _screws.color = UIFactory.INK_COLOR;
            _screws.enableAutoSizing = true;
            _screws.fontSizeMin = 12f;
            _screws.fontSizeMax = 20f;
        }

        InitScrewIcon(screws.rectTransform, screwdriverIcon);

        _restart = UIFactory.CreateButton(transform, "RestartNightButton", "", 20f, () => GameFlow.Instance.Retry());
        LocalizedText.Attach(_restart.GetComponentInChildren<TextMeshProUGUI>(), "hud.restart");
        UIFactory.SetRect((RectTransform)_restart.transform, new Vector2(0f, 0f), new Vector2(16f, 30f), new Vector2(200f, 64f));
        UIFactory.ScaleButtonBorder(_restart, RESTART_BORDER_SCALE);

        InitCloseButton(deskBellSprite);

        _messageBacking = UIFactory.CreatePanel(transform, "MessageBacking", MESSAGE_BACKING_COLOR);
        UIFactory.SetRect(_messageBacking.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, MESSAGE_TOP), new Vector2(MESSAGE_WIDTH, MESSAGE_HEIGHT));
        _messageBacking.raycastTarget = false;
        _message = UIFactory.CreateText(_messageBacking.transform, "MessageText", "", 24f, TextAlignmentOptions.Center);
        UIFactory.Stretch(_message.rectTransform);
        _message.margin = new Vector4(MESSAGE_PADDING, 2f, MESSAGE_PADDING, 2f);
        _message.enableAutoSizing = true;
        _message.fontSizeMin = 14f;
        _message.fontSizeMax = MESSAGE_FONT_MAX;
        _message.raycastTarget = false;
        _message.color = new Color(1f, 0.92f, 0.6f);
        _messageBacking.gameObject.SetActive(false);
    }

    private void InitScrewIcon(RectTransform panel, Texture2D icon)
    {
        if (icon == null)
        {
            return;
        }

        Image image = UIFactory.CreatePanel(panel, "ScrewdriverIcon", Color.white);
        image.sprite = Sprite.Create(icon, new Rect(0f, 0f, icon.width, icon.height), new Vector2(0.5f, 0.5f));
        image.preserveAspect = true;
        image.raycastTarget = false;
        RectTransform rect = image.rectTransform;
        rect.anchorMin = Vector2.one;
        rect.anchorMax = Vector2.one;
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(SCREW_ICON_SIZE, SCREW_ICON_SIZE);
        rect.anchoredPosition = new Vector2(-SCREW_ICON_INSET_X, -SCREW_ICON_INSET_Y);
        rect.localEulerAngles = new Vector3(0f, 0f, SCREW_ICON_TILT);
    }

    private static TextMeshProUGUI CreateHeadlineText(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, float maxSize)
    {
        TextMeshProUGUI text = UIFactory.CreateText(parent, name, "", maxSize, TextAlignmentOptions.Center);
        text.rectTransform.anchorMin = anchorMin;
        text.rectTransform.anchorMax = anchorMax;
        text.color = INK_COLOR;
        text.margin = new Vector4(4f, 1f, 4f, 1f);
        text.enableAutoSizing = true;
        text.fontSizeMin = 7f;
        text.fontSizeMax = maxSize;
        return text;
    }

    private void InitCloseButton(Sprite deskBellSprite)
    {
        _isBell = deskBellSprite != null;
        if (!_isBell)
        {
            _close = UIFactory.CreateButton(transform, "CloseNightButton", "", 20f, () => GameFlow.Instance.CloseNight());
            LocalizedText.Attach(_close.GetComponentInChildren<TextMeshProUGUI>(), "hud.close");
            UIFactory.SetRect((RectTransform)_close.transform, new Vector2(1f, 0f), new Vector2(-16f, 30f), new Vector2(230f, 64f));
            UIFactory.ScaleButtonBorder(_close, RESTART_BORDER_SCALE);
            return;
        }

        _close = UIFactory.CreateButton(transform, "CloseNightBell", "", 20f, RingBell, false);
        RectTransform rect = (RectTransform)_close.transform;
        UIFactory.SetRect(rect, new Vector2(1f, 0f), new Vector2(BELL_X, BELL_Y), new Vector2(BELL_SIZE, BELL_SIZE));
        rect.pivot = new Vector2(0.5f, 0f);
        Image bell = _close.GetComponent<Image>();
        bell.sprite = deskBellSprite;
        bell.type = Image.Type.Simple;
        bell.preserveAspect = true;
        bell.color = Color.white;
        TextMeshProUGUI caption = UIFactory.CreateText(transform, "CloseNightCaption", "", 16f, TextAlignmentOptions.Bottom);
        LocalizedText.Attach(caption, "hud.close");
        UIFactory.SetRect(caption.rectTransform, new Vector2(1f, 0f), new Vector2(BELL_X, BELL_Y + BELL_SIZE + 8f), new Vector2(180f, 24f));
        caption.rectTransform.pivot = new Vector2(0.5f, 0f);
        caption.color = UIFactory.CREAM_COLOR;
        caption.fontStyle = FontStyles.Bold;
        _closeCaption = caption.gameObject;
        _closeCaption.SetActive(false);
    }

    private void RefreshBellWiggle(bool isVisible)
    {
        if (!_isBell)
        {
            return;
        }

        if (!isVisible)
        {
            _bellTween?.Kill();
            return;
        }

        if (_bellTween != null && _bellTween.IsActive())
        {
            return;
        }

        RectTransform rect = (RectTransform)_close.transform;
        rect.localEulerAngles = new Vector3(0f, 0f, -BELL_WIGGLE_ANGLE);
        _bellTween = rect.DOLocalRotate(new Vector3(0f, 0f, BELL_WIGGLE_ANGLE), BELL_WIGGLE_SECONDS).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void RingBell()
    {
        _close.interactable = false;
        _bellTween?.Kill();
        RectTransform rect = (RectTransform)_close.transform;
        rect.localEulerAngles = Vector3.zero;
        AudioDirector.Instance.Play(ESound.BellTone);
        _bellTween = rect.DOPunchScale(Vector3.one * 0.2f, BELL_RING_SECONDS, 6).OnComplete(CloseNight);
    }

    private void CloseNight()
    {
        _close.interactable = true;
        GameFlow.Instance.CloseNight();
    }

    public void ShowMessage(string text)
    {
        _messageVersion++;
        if (OnMessageOverride != null && OnMessageOverride(text))
        {
            _message.text = "";
            _messageBacking.gameObject.SetActive(false);
            return;
        }

        _message.text = text;
        SetMessageWidth(text);
        _messageBacking.gameObject.SetActive(true);
        HideMessageAsync(_messageVersion).Forget();
    }

    // Fits the dark backing to the text, up to the full message width.
    private void SetMessageWidth(string text)
    {
        _message.enableAutoSizing = false;
        _message.fontSize = MESSAGE_FONT_MAX;
        float width = _message.GetPreferredValues(text).x + MESSAGE_PADDING * 2f;
        _message.enableAutoSizing = true;
        _messageBacking.rectTransform.sizeDelta = new Vector2(Mathf.Min(width, MESSAGE_WIDTH), MESSAGE_HEIGHT);
    }

    private void RefreshHud()
    {
        GameFlow flow = GameFlow.Instance;
        HotelState state = flow.State;
        NightDef night = flow.Night;
        NightResult preview = NightResolver.Evaluate(state);

        _builder.Clear();
        _builder.Append("<b>").Append(Localization.Format("hud.night", flow.NightLabel)).Append("</b>");
        _newspaper.text = _builder.ToString();
        _newspaperLine.text = StoryLines.GetHeadline(flow.Belief, flow.IsReopening);

        _builder.Clear();
        AppendGoal(Localization.Get("hud.stars"), preview.Stars, night.StarGoal, preview.Stars >= night.StarGoal);
        if (preview.BonusStars > 0)
        {
            _builder.Length--;
            _builder.Append(" <size=75%><color=#FFD27A>").Append(Localization.Format("hud.bonus", preview.BonusStars)).Append("</color></size>\n");
        }
        if (night.FloorGoal > 0)
        {
            AppendGoal(Localization.Get("hud.floor_goal"), preview.FloorLuckyCount, night.FloorGoal, preview.FloorLuckyCount >= night.FloorGoal);
        }

        // One unbroken line: if it is too long, the board text shrinks instead of wrapping.
        _builder.Append("<nobr>").Append(Localization.Get("hud.complaints")).Append(": <color=#").Append(ColorUtility.ToHtmlStringRGB(state.Strikes > 0 ? BAD_COLOR : GOOD_COLOR)).Append("><b>")
            .Append(state.Strikes).Append("</b></color> / ").Append(night.StrikeLimit);
        if (preview.ScaredCount > 0)
        {
            _builder.Append(" <size=75%><color=#").Append(ColorUtility.ToHtmlStringRGB(BAD_COLOR)).Append(">").Append(Localization.Format("hud.tomorrow", preview.ScaredCount)).Append("</color></size>");
        }

        _builder.Append("</nobr>");

        _goals.text = _builder.ToString();
        bool isKorean = Localization.Instance.Language == ELanguage.Korean;
        if (_goals.enableAutoSizing)
        {
            _goals.fontSizeMax = isKorean ? GOALS_KOREAN_FONT_SIZE : GOALS_FONT_SIZE;
        }

        _goals.margin = isKorean ? _goalsMargin + new Vector4(0f, -GOALS_KOREAN_RAISE, 0f, GOALS_KOREAN_RAISE) : _goalsMargin;

        _builder.Clear();
        _builder.Append(Localization.Get("hud.screwdrivers")).Append("\n<size=28><b>").Append(state.RemainingScrews).Append("</b></size>");
        if (state.JackpotCount > 0)
        {
            _builder.Append(" <size=16>");
            if (isKorean)
            {
                _builder.Append(GIFT_KOREAN_OFFSET);
            }

            _builder.Append("(").Append(Localization.Format("hud.gift", state.JackpotCount)).Append(")</size>");
        }

        _screws.text = _builder.ToString();
        _restart.interactable = flow.IsPlanning;
        bool isCloseVisible = flow.IsPlanning && state.IsAllCheckedIn;
        _close.gameObject.SetActive(isCloseVisible);
        if (_closeCaption != null)
        {
            _closeCaption.SetActive(isCloseVisible);
        }
        RefreshBellWiggle(isCloseVisible);
    }

    private void RefreshState(EGameState state)
    {
        RefreshHud();
    }

    private void AppendGoal(string label, int value, int goal, bool isMet)
    {
        string color = ColorUtility.ToHtmlStringRGB(isMet ? GOOD_COLOR : BAD_COLOR);
        _builder.Append(label).Append(": <color=#").Append(color).Append("><b>").Append(value).Append("</b></color> / ").Append(goal).Append('\n');
    }

    private async UniTaskVoid HideMessageAsync(int version)
    {
        await UniTask.Delay(TimeSpan.FromSeconds(MESSAGE_SECONDS), cancellationToken: _destroyToken);
        if (version == _messageVersion)
        {
            _message.text = "";
            _messageBacking.gameObject.SetActive(false);
        }
    }

    private void UnsubscribeLanguage()
    {
        Localization.Instance.OnLanguageChanged -= RefreshHud;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnHotelChanged -= RefreshHud;
        GameFlow.Instance.OnStateChanged -= RefreshState;
        GameFlow.Instance.OnMessage -= ShowMessage;
    }
}
