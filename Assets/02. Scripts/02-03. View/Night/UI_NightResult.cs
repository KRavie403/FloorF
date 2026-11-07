using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_NightResult : MonoBehaviour
{
    private const string FAIL_LINE = "Bad night. The numbers go back at dawn. Try again.";
    private const string ENDING_LINE = "No number is unlucky. Only unloved.";

    private GameObject _layer;
    private TextMeshProUGUI _title;
    private TextMeshProUGUI _body;
    private Button _nextButton;
    private Button _retryButton;
    private Button _restartButton;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += RefreshResult;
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
        Image blocker = UIFactory.CreatePanel(transform, "ResultBlocker", new Color(0f, 0f, 0f, 0.45f));
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;

        Image panel = UIFactory.CreatePanel(blocker.transform, "ResultPanel", new Color(0.1f, 0.11f, 0.15f, 0.97f));
        UIFactory.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(560f, 380f));
        panel.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        _title = UIFactory.CreateText(panel.transform, "ResultTitle", "", 34f, TextAlignmentOptions.Top);
        _title.margin = new Vector4(16f, 18f, 16f, 0f);
        _body = UIFactory.CreateText(panel.transform, "ResultBody", "", 22f, TextAlignmentOptions.Center);
        _body.margin = new Vector4(24f, 60f, 24f, 80f);

        _nextButton = CreatePanelButton(panel.transform, "NextNightButton", "Next night", () => GameFlow.Instance.NextNight());
        _retryButton = CreatePanelButton(panel.transform, "RetryButton", "Try again", () => GameFlow.Instance.Retry());
        _restartButton = CreatePanelButton(panel.transform, "RestartButton", "Play again", () => GameFlow.Instance.Restart());
        _layer.SetActive(false);
    }

    private void RefreshResult(EGameState state)
    {
        if (state == EGameState.NightResult)
        {
            ShowNightResult(GameFlow.Instance);
            return;
        }

        if (state == EGameState.Ending)
        {
            GameFlow flow = GameFlow.Instance;
            ShowPanel("Floor F is full", $"{ENDING_LINE}\n\nHappy guests on F: {flow.Belief}\nTimes closed by complaints: {flow.Suspensions}", _restartButton);
            return;
        }

        _layer.SetActive(false);
    }

    private void ShowNightResult(GameFlow flow)
    {
        NightResult result = flow.LastResult;
        if (result.IsCaught)
        {
            _layer.SetActive(false);
            return;
        }

        NightDef night = flow.Night;
        string goals = $"Stars {result.Stars} / {night.StarGoal}";
        if (night.FloorGoal > 0)
        {
            goals += $"\nLucky guests on F {result.FloorLuckyCount} / {night.FloorGoal}";
        }

        goals += $"\nComplaints {flow.State.Strikes} / {night.StrikeLimit}";

        if (result.IsSuccess)
        {
            UIFactory.SetButtonLabel(_nextButton, flow.IsLastNight ? "See the ending" : "Next night");
            ShowPanel($"Night {flow.NightLabel} - Lucky night!", goals, _nextButton);
            return;
        }

        string reasons = "";
        if (result.Stars < night.StarGoal)
        {
            reasons += "\nNot enough stars.";
        }

        if (result.FloorLuckyCount < night.FloorGoal)
        {
            reasons += "\nNot enough lucky guests on F.";
        }

        ShowPanel($"Night {flow.NightLabel} - Bad night", $"{goals}\n<color=#FF6A5A>{reasons.TrimStart()}</color>\n<size=18>{FAIL_LINE}</size>", _retryButton);
    }

    private void ShowPanel(string title, string body, Button action)
    {
        _title.text = title;
        _body.text = body;
        _nextButton.gameObject.SetActive(action == _nextButton);
        _retryButton.gameObject.SetActive(action == _retryButton);
        _restartButton.gameObject.SetActive(action == _restartButton);
        _layer.SetActive(true);
    }

    private static Button CreatePanelButton(Transform parent, string name, string label, UnityEngine.Events.UnityAction onClick)
    {
        Button button = UIFactory.CreateButton(parent, name, label, 24f, onClick);
        RectTransform rect = (RectTransform)button.transform;
        UIFactory.SetRect(rect, new Vector2(0.5f, 0f), new Vector2(0f, 18f), new Vector2(200f, 50f));
        return button;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= RefreshResult;
    }
}
