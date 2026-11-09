using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_Settings : MonoBehaviour
{
    private const string MASTER_KEY = "FloorF.Volume";
    private const float DEFAULT_MASTER = 0.8f;
    private const float ROW_HEIGHT = 56f;
    private const float ICON_SIZE = 80f;
    private const float PULL_SECONDS = 0.25f;
    private const float PULL_DISTANCE = 18f;
    private const float SWAY_ANGLE = 4f;
    private const float SWAY_SECONDS = 1.6f;
    private const float HOVER_DISTANCE = 10f;
    private const float HOVER_SECONDS = 0.15f;
    private const float BELL_LIFT = 24f;

    private const float BELL_WIDTH = 56f;

    private static readonly Vector2 BELL_HOME = new Vector2(-8f - BELL_WIDTH / 2f, BELL_LIFT);
    private static readonly Color BLOCKER_COLOR = new Color(0f, 0f, 0f, 0.55f);
    private static readonly Color TITLE_COLOR = new Color(0.52f, 0.35f, 0.18f, 1f);
    private static readonly Color PANEL_COLOR = new Color(0.1f, 0.11f, 0.15f, 0.97f);
    private static readonly Color ROPE_COLOR = new Color(0.55f, 0.12f, 0.12f, 1f);
    private static readonly Color BELL_COLOR = new Color(0.95f, 0.75f, 0.3f, 1f);

    private GameObject _layer;
    private RectTransform _bellPull;
    private Tween _pullTween;
    private Tween _swayTween;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
    }

    private void OnDisable()
    {
        _pullTween?.Kill();
        _swayTween?.Kill();
        Time.timeScale = 1f;
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init(Sprite bellPullSprite, Sprite resumeIcon, Sprite titleIcon)
    {
        AudioListener.volume = PlayerPrefs.GetFloat(MASTER_KEY, DEFAULT_MASTER);
        InitBellPull(bellPullSprite);

        Image blocker = UIFactory.CreatePanel(transform, "SettingsBlocker", BLOCKER_COLOR);
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;

        Image panel = UIFactory.CreatePanel(_layer.transform, "SettingsPanel", PANEL_COLOR);
        UIFactory.SetRect(panel.rectTransform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600f, 520f));
        panel.rectTransform.pivot = new Vector2(0.5f, 0.5f);

        TextMeshProUGUI title = UIFactory.CreateText(panel.transform, "SettingsTitle", "Settings", 34f, TextAlignmentOptions.Top);
        title.margin = new Vector4(16f, 20f, 16f, 0f);
        title.fontStyle = FontStyles.Bold;
        UIFactory.SetDisplayFont(title);
        bool isPaper = UIFactory.SetPanelSkin(panel);
        if (isPaper)
        {
            title.margin = new Vector4(16f, 84f, 16f, 0f);
            title.fontStyle = FontStyles.Normal;
            title.color = TITLE_COLOR;
        }

        AudioDirector audio = AudioDirector.Instance;
        Color labelColor = isPaper ? UIFactory.INK_COLOR : Color.white;
        CreateRow(panel.transform, 0, "Volume", AudioListener.volume, SetMaster, labelColor);
        CreateRow(panel.transform, 1, "Music", audio.MusicSetting, audio.SetMusicSetting, labelColor);
        CreateRow(panel.transform, 2, "Effects", audio.EffectSetting, audio.SetEffectSetting, labelColor);

        CreateIconButton(panel.transform, "ResumeButton", "Resume", resumeIcon, new Vector2(-80f, 100f), Close);
        CreateIconButton(panel.transform, "BackToTitleButton", "Title", titleIcon, new Vector2(80f, 100f), BackToTitle);

        _layer.SetActive(false);
    }

    private void InitBellPull(Sprite bellPullSprite)
    {
        _bellPull = UIFactory.CreateRect(transform, "BellPull");
        UIFactory.SetRect(_bellPull, new Vector2(1f, 1f), BELL_HOME, new Vector2(BELL_WIDTH, 130f));
        Image hitArea = _bellPull.gameObject.AddComponent<Image>();
        hitArea.color = Color.clear;
        Button button = _bellPull.gameObject.AddComponent<Button>();
        button.transition = Selectable.Transition.None;
        button.onClick.AddListener(PullBell);

        _bellPull.pivot = new Vector2(0.5f, 1f);
        _bellPull.anchoredPosition = BELL_HOME;
        InitBellHover();
        if (bellPullSprite != null)
        {
            Image image = UIFactory.CreatePanel(_bellPull, "BellPullImage", Color.white);
            UIFactory.Stretch(image.rectTransform);
            image.sprite = bellPullSprite;
            image.preserveAspect = true;
            image.raycastTarget = false;
            StartSway();
            return;
        }

        Image rope = UIFactory.CreatePanel(_bellPull, "Rope", ROPE_COLOR);
        UIFactory.SetRect(rope.rectTransform, new Vector2(0.5f, 1f), Vector2.zero, new Vector2(8f, 90f));
        rope.rectTransform.pivot = new Vector2(0.5f, 1f);
        rope.raycastTarget = false;
        Image bell = UIFactory.CreatePanel(_bellPull, "Bell", BELL_COLOR);
        bell.sprite = TempCircleSprite.Get();
        UIFactory.SetRect(bell.rectTransform, new Vector2(0.5f, 0f), new Vector2(0f, 4f), new Vector2(40f, 40f));
        bell.rectTransform.pivot = new Vector2(0.5f, 0f);
        bell.raycastTarget = false;
        StartSway();
    }

    private void InitBellHover()
    {
        EventTrigger trigger = _bellPull.gameObject.AddComponent<EventTrigger>();
        AddTrigger(trigger, EventTriggerType.PointerEnter, ShowBellHover);
        AddTrigger(trigger, EventTriggerType.PointerExit, HideBellHover);
    }

    private static void AddTrigger(EventTrigger trigger, EventTriggerType type, UnityAction action)
    {
        EventTrigger.Entry entry = new EventTrigger.Entry();
        entry.eventID = type;
        entry.callback.AddListener(_ => action());
        trigger.triggers.Add(entry);
    }

    private void ShowBellHover()
    {
        _pullTween?.Kill();
        _pullTween = _bellPull.DOAnchorPosY(BELL_HOME.y - HOVER_DISTANCE, HOVER_SECONDS).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    private void HideBellHover()
    {
        _pullTween?.Kill();
        _pullTween = _bellPull.DOAnchorPosY(BELL_HOME.y, HOVER_SECONDS).SetEase(Ease.OutQuad).SetUpdate(true);
    }

    private void StartSway()
    {
        _swayTween?.Kill();
        _bellPull.localEulerAngles = new Vector3(0f, 0f, -SWAY_ANGLE);
        _swayTween = _bellPull.DOLocalRotate(new Vector3(0f, 0f, SWAY_ANGLE), SWAY_SECONDS).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void HandleState(EGameState state)
    {
        _bellPull.gameObject.SetActive(state != EGameState.Opening);
    }

    private void PullBell()
    {
        AudioDirector.Instance.PlayDigit(7, 0);
        _pullTween?.Kill();
        _bellPull.anchoredPosition = BELL_HOME;
        _pullTween = _bellPull.DOAnchorPosY(BELL_HOME.y - PULL_DISTANCE, PULL_SECONDS).SetLoops(2, LoopType.Yoyo).SetUpdate(true).OnComplete(Open);
    }

    private void Open()
    {
        _layer.SetActive(true);
        Time.timeScale = 0f;
    }

    private void Close()
    {
        _layer.SetActive(false);
        Time.timeScale = 1f;
    }

    private void BackToTitle()
    {
        Close();
        GameFlow.Instance.ReturnToTitle();
    }

    private static void CreateIconButton(Transform parent, string name, string label, Sprite icon, Vector2 position, UnityAction onClick)
    {
        Button button = UIFactory.CreateButton(parent, name, icon == null ? label : "", 22f, onClick);
        RectTransform rect = (RectTransform)button.transform;
        UIFactory.SetRect(rect, new Vector2(0.5f, 0f), position, icon == null ? new Vector2(130f, 56f) : new Vector2(ICON_SIZE, ICON_SIZE));
        rect.pivot = new Vector2(0.5f, 0f);
        if (icon == null)
        {
            return;
        }

        Image image = button.GetComponent<Image>();
        image.sprite = icon;
        image.color = Color.white;
        image.preserveAspect = true;
    }

    private static void CreateRow(Transform parent, int row, string label, float value, UnityAction<float> onChanged, Color labelColor)
    {
        float y = -150f - row * ROW_HEIGHT;
        TextMeshProUGUI text = UIFactory.CreateText(parent, $"{label}Label", label, 22f, TextAlignmentOptions.Left);
        UIFactory.SetRect(text.rectTransform, new Vector2(0f, 1f), new Vector2(130f, y), new Vector2(130f, 36f));
        text.color = labelColor;
        text.fontStyle = FontStyles.Bold;
        Slider slider = UIFactory.CreateSlider(parent, $"{label}Slider", value, onChanged);
        UIFactory.SetRect((RectTransform)slider.transform, new Vector2(0f, 1f), new Vector2(265f, y - 8f), new Vector2(200f, 20f));
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }

    private static void SetMaster(float volume)
    {
        AudioListener.volume = volume;
        PlayerPrefs.SetFloat(MASTER_KEY, volume);
    }
}
