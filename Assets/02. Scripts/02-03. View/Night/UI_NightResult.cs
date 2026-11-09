using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_NightResult : MonoBehaviour
{
    private const float PANEL_WIDTH = 600f;
    private const float PANEL_HEIGHT = 470f;
    private const float BOARD_SLICE_SCALE = 3f;
    private const float BUTTON_BOTTOM = 62f;
    private const float BUTTON_WIDTH = 240f;
    private const float BUTTON_HEIGHT = 74f;
    private const float BUTTON_FONT_SIZE = 22f;
    private const float BUTTON_BORDER_SCALE = 1.5f;
    private const float ENDING_DELAY_SECONDS = 3f;
    private const string FAIL_LINE = "Bad night. The numbers go back at dawn. Try again.";

    private GameObject _layer;
    private TextMeshProUGUI _title;
    private TextMeshProUGUI _body;
    private Button _nextButton;
    private Button _retryButton;
    private Button _restartButton;
    private System.Threading.CancellationToken _destroyToken;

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

    public void Init(Sprite boardSprite)
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();
        Image blocker = UIFactory.CreatePanel(transform, "ResultBlocker", new Color(0f, 0f, 0f, 0.45f));
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;

        Image panel = UIFactory.CreatePanel(blocker.transform, "ResultPanel", new Color(0.1f, 0.11f, 0.15f, 0.97f));
        UIFactory.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(PANEL_WIDTH, PANEL_HEIGHT));
        panel.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        bool isBoard = boardSprite != null;
        if (isBoard)
        {
            panel.sprite = boardSprite;
            panel.type = Image.Type.Sliced;
            panel.pixelsPerUnitMultiplier = BOARD_SLICE_SCALE;
            panel.color = Color.white;
        }

        _title = UIFactory.CreateText(panel.transform, "ResultTitle", "", 34f, TextAlignmentOptions.Top);
        _title.margin = new Vector4(36f, isBoard ? 40f : 18f, 36f, 0f);
        UIFactory.SetDisplayFont(_title);
        _body = UIFactory.CreateText(panel.transform, "ResultBody", "", 22f, TextAlignmentOptions.Center);
        _body.margin = new Vector4(44f, 96f, 44f, 110f);
        if (isBoard)
        {
            _title.color = UIFactory.CREAM_COLOR;
            _body.color = UIFactory.CREAM_COLOR;
        }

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
            goals += $"\nGood nights on F {result.FloorLuckyCount} / {night.FloorGoal}";
        }

        goals += $"\nComplaints {flow.State.Strikes} / {night.StrikeLimit}";

        if (result.IsSuccess)
        {
            if (flow.IsLastNight)
            {
                ShowPanel($"Night {flow.NightLabel} - Lucky night!", goals, null);
                GoToEndingAsync().Forget();
                return;
            }

            UIFactory.SetButtonLabel(_nextButton, "Next night");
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
            reasons += "\nFloor F needs more good nights.";
        }

        ShowPanel($"Night {flow.NightLabel} - Bad night", $"{goals}\n<color=#FF6A5A>{reasons.TrimStart()}</color>\n<size=18>{FAIL_LINE}</size>", _retryButton);
    }

    private async UniTaskVoid GoToEndingAsync()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(ENDING_DELAY_SECONDS), cancellationToken: _destroyToken);
        if (GameFlow.Instance.CurrentState == EGameState.NightResult)
        {
            GameFlow.Instance.NextNight();
        }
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
        Button button = UIFactory.CreateButton(parent, name, label, BUTTON_FONT_SIZE, onClick);
        RectTransform rect = (RectTransform)button.transform;
        UIFactory.SetRect(rect, new Vector2(0.5f, 0f), new Vector2(0f, BUTTON_BOTTOM), new Vector2(BUTTON_WIDTH, BUTTON_HEIGHT));
        UIFactory.ScaleButtonBorder(button, BUTTON_BORDER_SCALE);
        return button;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= RefreshResult;
    }
}
