using System;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Hud : MonoBehaviour
{
    private const float MESSAGE_SECONDS = 2.4f;
    private const float NEWSPAPER_WIDTH = 190f;
    private const float NEWSPAPER_ASPECT = 977f / 939f;
    private const float NEWSPAPER_TILT = 3f;
    private const float HEADLINE_TILT = 8f;

    private static readonly Color GOOD_COLOR = new Color(0.55f, 1f, 0.55f);
    private static readonly Color BAD_COLOR = new Color(1f, 0.4f, 0.35f);
    private static readonly Color CLOSE_COLOR = new Color(0.85f, 0.65f, 0.15f, 1f);
    private static readonly Vector2 HEADLINE_MIN = new Vector2(0.11f, 0.53f);
    private static readonly Vector2 HEADLINE_MAX = new Vector2(0.89f, 0.79f);

    private readonly StringBuilder _builder = new StringBuilder();
    private TextMeshProUGUI _newspaper;
    private TextMeshProUGUI _goals;
    private TextMeshProUGUI _screws;
    private RectTransform _screwPanel;
    private TextMeshProUGUI _message;
    private Button _restart;
    private Button _close;
    private int _messageVersion;
    private CancellationToken _destroyToken;

    public RectTransform ScrewPanel => _screwPanel;
    public RectTransform CloseButton => (RectTransform)_close.transform;

    private void OnEnable()
    {
        GameFlow.Instance.OnHotelChanged += RefreshHud;
        GameFlow.Instance.OnStateChanged += RefreshState;
        GameFlow.Instance.OnMessage += ShowMessage;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init(Sprite newspaperSprite)
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();

        Image paper = UIFactory.CreatePanel(transform, "Newspaper", Color.white);
        paper.sprite = newspaperSprite;
        paper.preserveAspect = true;
        UIFactory.SetRect(paper.rectTransform, new Vector2(0f, 1f), new Vector2(10f, -8f), new Vector2(NEWSPAPER_WIDTH, NEWSPAPER_WIDTH * NEWSPAPER_ASPECT));
        paper.rectTransform.localEulerAngles = new Vector3(0f, 0f, NEWSPAPER_TILT);
        _newspaper = UIFactory.CreateText(paper.transform, "HeadlineText", "", 22f, TextAlignmentOptions.Center);
        _newspaper.rectTransform.anchorMin = HEADLINE_MIN;
        _newspaper.rectTransform.anchorMax = HEADLINE_MAX;
        _newspaper.rectTransform.localEulerAngles = new Vector3(0f, 0f, HEADLINE_TILT);
        _newspaper.color = new Color(0.16f, 0.11f, 0.07f);
        _newspaper.margin = new Vector4(4f, 2f, 4f, 2f);
        _newspaper.enableAutoSizing = true;
        _newspaper.fontSizeMin = 9f;
        _newspaper.fontSizeMax = 22f;

        Image goals = UIFactory.CreatePanel(transform, "Goals", UIFactory.PANEL_COLOR);
        UIFactory.SetRect(goals.rectTransform, new Vector2(1f, 1f), new Vector2(-12f, -12f), new Vector2(250f, 96f));
        _goals = UIFactory.CreateText(goals.transform, "GoalsText", "", 20f, TextAlignmentOptions.TopLeft);
        _goals.margin = new Vector4(10f, 8f, 10f, 8f);

        Image screws = UIFactory.CreatePanel(transform, "Screwdrivers", UIFactory.PANEL_COLOR);
        UIFactory.SetRect(screws.rectTransform, new Vector2(1f, 0.5f), new Vector2(-12f, 40f), new Vector2(170f, 64f));
        _screwPanel = screws.rectTransform;
        _screws = UIFactory.CreateText(screws.transform, "ScrewdriversText", "", 20f, TextAlignmentOptions.Center);

        _restart = UIFactory.CreateButton(transform, "RestartNightButton", "Restart night", 20f, () => GameFlow.Instance.Retry());
        UIFactory.SetRect((RectTransform)_restart.transform, new Vector2(0f, 0f), new Vector2(12f, 14f), new Vector2(150f, 44f));

        _close = UIFactory.CreateButton(transform, "CloseNightButton", "Close for\nthe night", 22f, () => GameFlow.Instance.CloseNight());
        UIFactory.SetRect((RectTransform)_close.transform, new Vector2(1f, 0f), new Vector2(-12f, 14f), new Vector2(150f, 96f));
        _close.GetComponent<Image>().color = CLOSE_COLOR;

        _message = UIFactory.CreateText(transform, "MessageText", "", 24f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_message.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(700f, 40f));
        _message.color = new Color(1f, 0.92f, 0.6f);
    }

    public void ShowMessage(string text)
    {
        _messageVersion++;
        _message.text = text;
        HideMessageAsync(_messageVersion).Forget();
    }

    private void RefreshHud()
    {
        GameFlow flow = GameFlow.Instance;
        HotelState state = flow.State;
        NightDef night = flow.Night;
        NightResult preview = NightResolver.Evaluate(state);

        _builder.Clear();
        _builder.Append("<b>Night ").Append(flow.NightLabel).Append("</b>\n<size=65%>").Append(StoryLines.GetHeadline(flow.Belief, flow.IsReopening)).Append("</size>");

        _newspaper.text = _builder.ToString();

        _builder.Clear();
        AppendGoal("Stars", preview.Stars, night.StarGoal, preview.Stars >= night.StarGoal);
        if (night.FloorGoal > 0)
        {
            AppendGoal("Lucky guests on F", preview.FloorLuckyCount, night.FloorGoal, preview.FloorLuckyCount >= night.FloorGoal);
        }

        _builder.Append("Complaints: <color=#").Append(ColorUtility.ToHtmlStringRGB(state.Strikes > 0 ? BAD_COLOR : GOOD_COLOR)).Append("><b>")
            .Append(state.Strikes).Append("</b></color> / ").Append(night.StrikeLimit);
        _goals.text = _builder.ToString();

        _builder.Clear();
        _builder.Append("Screwdrivers\n<size=28><b>").Append(state.RemainingScrews).Append("</b></size>");
        if (state.JackpotCount > 0)
        {
            _builder.Append(" <size=16>(+").Append(state.JackpotCount).Append(" gift)</size>");
        }

        _screws.text = _builder.ToString();
        _restart.interactable = flow.IsPlanning;
        _close.gameObject.SetActive(flow.IsPlanning && state.IsAllCheckedIn);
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
        }
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnHotelChanged -= RefreshHud;
        GameFlow.Instance.OnStateChanged -= RefreshState;
        GameFlow.Instance.OnMessage -= ShowMessage;
    }
}
