using System;
using System.Text;
using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Hud : MonoBehaviour
{
    private const float MESSAGE_SECONDS = 2.2f;

    private static readonly Color GOOD_COLOR = new Color(0.55f, 1f, 0.55f);
    private static readonly Color BAD_COLOR = new Color(1f, 0.4f, 0.35f);
    private static readonly Color LIGHTS_OUT_COLOR = new Color(0.85f, 0.65f, 0.15f, 1f);

    private readonly StringBuilder _builder = new StringBuilder();
    private TextMeshProUGUI _newspaper;
    private TextMeshProUGUI _goals;
    private TextMeshProUGUI _screws;
    private TextMeshProUGUI _message;
    private Button _lightsOut;
    private Button _undo;
    private Button _reset;
    private int _messageVersion;
    private CancellationToken _destroyToken;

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

    public void Init()
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();

        Image paper = UIFactory.CreatePanel(transform, "Newspaper", new Color(0.93f, 0.9f, 0.82f, 0.95f));
        UIFactory.SetRect(paper.rectTransform, new Vector2(0f, 1f), new Vector2(12f, -12f), new Vector2(250f, 96f));
        _newspaper = UIFactory.CreateText(paper.transform, "NewspaperText", "", 20f, TextAlignmentOptions.TopLeft);
        _newspaper.color = new Color(0.12f, 0.1f, 0.08f);
        _newspaper.margin = new Vector4(10f, 8f, 10f, 8f);

        Image goals = UIFactory.CreatePanel(transform, "Goals", UIFactory.PANEL_COLOR);
        UIFactory.SetRect(goals.rectTransform, new Vector2(1f, 1f), new Vector2(-12f, -12f), new Vector2(230f, 96f));
        _goals = UIFactory.CreateText(goals.transform, "GoalsText", "", 20f, TextAlignmentOptions.TopLeft);
        _goals.margin = new Vector4(10f, 8f, 10f, 8f);

        Image screws = UIFactory.CreatePanel(transform, "Screwdrivers", UIFactory.PANEL_COLOR);
        UIFactory.SetRect(screws.rectTransform, new Vector2(1f, 0.5f), new Vector2(-12f, 40f), new Vector2(170f, 64f));
        _screws = UIFactory.CreateText(screws.transform, "ScrewdriversText", "", 20f, TextAlignmentOptions.Center);

        _undo = UIFactory.CreateButton(transform, "UndoButton", "Undo", 20f, () => GameFlow.Instance.Undo());
        UIFactory.SetRect((RectTransform)_undo.transform, new Vector2(0f, 0f), new Vector2(12f, 66f), new Vector2(140f, 44f));
        _reset = UIFactory.CreateButton(transform, "ResetButton", "Reset night", 20f, () => GameFlow.Instance.ResetNight());
        UIFactory.SetRect((RectTransform)_reset.transform, new Vector2(0f, 0f), new Vector2(12f, 14f), new Vector2(140f, 44f));

        _lightsOut = UIFactory.CreateButton(transform, "LightsOutButton", "Lights Out", 24f, () => GameFlow.Instance.LightsOut());
        UIFactory.SetRect((RectTransform)_lightsOut.transform, new Vector2(1f, 0f), new Vector2(-12f, 14f), new Vector2(160f, 96f));
        _lightsOut.GetComponent<Image>().color = LIGHTS_OUT_COLOR;

        _message = UIFactory.CreateText(transform, "MessageText", "", 24f, TextAlignmentOptions.Center);
        UIFactory.SetRect(_message.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, -16f), new Vector2(640f, 40f));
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
        NightDef night = flow.Night;
        NightResult preview = NightResolver.Evaluate(flow.State, flow.Fortune);

        _builder.Clear();
        _builder.Append("<size=26><b>Night ").Append(flow.NightLabel).Append("</b></size>  <size=16>(").Append(flow.NightNumber).Append(" of ").Append(flow.NightCount).Append(")</size>\n");
        _builder.Append("Today's number: <b>").Append(flow.Fortune.HasValue ? flow.Fortune.Value.ToString() : "-").Append("</b>");
        if (flow.Fortune.HasValue)
        {
            _builder.Append(" <size=15>(+1 if on a plate)</size>");
        }

        _builder.Append('\n');
        if (night.FloorGoal > 0 || flow.Belief > 0)
        {
            _builder.Append("Happy guests on F so far: ").Append(flow.Belief);
        }
        _newspaper.text = _builder.ToString();

        _builder.Clear();
        AppendGoal("Stars", preview.Stars, night.StarGoal, preview.Stars >= night.StarGoal);
        AppendGoal("Suspicion", preview.Suspicion, night.SuspicionLimit, preview.Suspicion <= night.SuspicionLimit);
        if (night.FloorGoal > 0)
        {
            AppendGoal("Lucky guests on F", preview.FloorLuckyCount, night.FloorGoal, preview.FloorLuckyCount >= night.FloorGoal);
        }

        _goals.text = _builder.ToString();

        _builder.Clear();
        _builder.Append("Screwdrivers\n<size=28><b>").Append(flow.State.RemainingScrews).Append("</b></size> / ").Append(night.Screws);
        _screws.text = _builder.ToString();

        bool isReady = flow.State.IsAllAssigned;
        bool isOverLimit = preview.Suspicion > night.SuspicionLimit;
        _lightsOut.interactable = flow.IsPlanning && isReady;
        UIFactory.SetButtonLabel(_lightsOut, isOverLimit && isReady ? "Lights Out\n<size=16>Too suspicious!</size>" : "Lights Out");
        _undo.interactable = flow.IsPlanning && flow.State.CanUndo;
        _reset.interactable = flow.IsPlanning;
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
