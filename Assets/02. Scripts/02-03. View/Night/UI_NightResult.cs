using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_NightResult : MonoBehaviour
{
    private const float RESULT_LINE_SPACING = 22f;
    private const float PANEL_WIDTH = 600f;
    private const float PANEL_HEIGHT = 470f;
    private const float BOARD_SLICE_SCALE = 3f;
    private const float BUTTON_BOTTOM = 62f;
    private const float BUTTON_WIDTH = 240f;
    private const float BUTTON_HEIGHT = 84f;
    private const float BUTTON_FONT_SIZE = 22f;
    private const float BUTTON_BORDER_SCALE = 1.9f;
    private const float ENDING_DELAY_SECONDS = 3f;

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
        Localization.Instance.OnLanguageChanged += RefreshTexts;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }

        if (Localization.HasInstance)
        {
            UnsubscribeLanguage();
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
        _body.margin = new Vector4(44f, 90f, 44f, 160f);
        _body.lineSpacing = RESULT_LINE_SPACING;
        if (isBoard)
        {
            _title.color = UIFactory.CREAM_COLOR;
            _body.color = UIFactory.CREAM_COLOR;
        }

        _nextButton = CreatePanelButton(panel.transform, "NextNightButton", "result.next", () => GameFlow.Instance.NextNight());
        _retryButton = CreatePanelButton(panel.transform, "RetryButton", "result.retry", () => GameFlow.Instance.Retry());
        _restartButton = CreatePanelButton(panel.transform, "RestartButton", "result.play_again", () => GameFlow.Instance.Restart());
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

        Button action = result.IsSuccess ? (flow.IsLastNight ? null : _nextButton) : _retryButton;
        RefreshTexts();
        ShowPanel(action);
        if (result.IsSuccess && flow.IsLastNight)
        {
            GoToEndingAsync().Forget();
        }
    }

    private void RefreshTexts()
    {
        GameFlow flow = GameFlow.Instance;
        NightResult result = flow.LastResult;
        if (result is null || result.IsCaught)
        {
            return;
        }

        NightDef night = flow.Night;
        string goals = Localization.Format("result.stars", result.Stars, night.StarGoal);
        if (result.BonusStars > 0)
        {
            goals += $"  <size=80%><color=#FFD27A>{Localization.Format("result.bonus", result.BonusStars)}</color></size>";
        }

        if (night.FloorGoal > 0)
        {
            goals += "\n" + Localization.Format("result.floor", result.FloorLuckyCount, night.FloorGoal);
        }

        goals += "\n" + Localization.Format("result.complaints", flow.State.Strikes, night.StrikeLimit);
        if (result.ScaredCount > 0)
        {
            goals += "\n" + Localization.Format("result.tomorrow", result.ScaredCount);
        }

        if (result.IsSuccess)
        {
            _title.text = Localization.Format("result.lucky_title", flow.NightLabel);
            _body.text = goals;
            return;
        }

        string reasons = "";
        if (result.Stars < night.StarGoal)
        {
            reasons += "\n" + Localization.Get("result.not_enough_stars");
        }

        if (result.FloorLuckyCount < night.FloorGoal)
        {
            reasons += "\n" + Localization.Get("result.floor_needs");
        }

        _title.text = Localization.Format("result.bad_title", flow.NightLabel);
        _body.text = $"{goals}\n<color=#FF6A5A>{reasons.TrimStart()}</color>\n<size=18>{Localization.Get("result.fail_line")}</size>";
    }

    private async UniTaskVoid GoToEndingAsync()
    {
        await UniTask.Delay(TimeSpan.FromSeconds(ENDING_DELAY_SECONDS), cancellationToken: _destroyToken);
        if (GameFlow.Instance.CurrentState == EGameState.NightResult)
        {
            GameFlow.Instance.NextNight();
        }
    }

    private void ShowPanel(Button action)
    {
        _nextButton.gameObject.SetActive(action == _nextButton);
        _retryButton.gameObject.SetActive(action == _retryButton);
        _restartButton.gameObject.SetActive(action == _restartButton);
        _layer.SetActive(true);
    }

    private static Button CreatePanelButton(Transform parent, string name, string labelKey, UnityEngine.Events.UnityAction onClick)
    {
        Button button = UIFactory.CreateButton(parent, name, "", BUTTON_FONT_SIZE, onClick);
        LocalizedText.Attach(button.GetComponentInChildren<TextMeshProUGUI>(), labelKey);
        RectTransform rect = (RectTransform)button.transform;
        UIFactory.SetRect(rect, new Vector2(0.5f, 0f), new Vector2(0f, BUTTON_BOTTOM), new Vector2(BUTTON_WIDTH, BUTTON_HEIGHT));
        UIFactory.ScaleButtonBorder(button, BUTTON_BORDER_SCALE);
        return button;
    }

    private void UnsubscribeLanguage()
    {
        Localization.Instance.OnLanguageChanged -= RefreshTexts;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= RefreshResult;
    }
}
