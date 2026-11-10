using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_SuspensionCutscene : MonoBehaviour
{
    private const float LINE_SECONDS = 0.7f;
    private const float STAMP_SECONDS = 0.25f;
    private const float STAMP_START_SCALE = 3f;

    private static readonly Color STAMP_COLOR = new Color(0.9f, 0.15f, 0.15f);
    private static readonly Color NOTE_COLOR = new Color(1f, 0.85f, 0.5f);

    private GameObject _layer;
    private TextMeshProUGUI _phone;
    private TextMeshProUGUI _notes;
    private TextMeshProUGUI _stamp;
    private TextMeshProUGUI _caption;
    private Button _reopen;
    private Tween _stampTween;
    private CancellationToken _destroyToken;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
    }

    private void OnDisable()
    {
        _stampTween?.Kill();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init()
    {
        _destroyToken = this.GetCancellationTokenOnDestroy();
        Image blocker = UIFactory.CreatePanel(transform, "SuspensionBlocker", new Color(0.02f, 0.02f, 0.04f, 0.88f));
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;

        _phone = CreateLine(blocker.transform, "PhoneText", "suspension.phone", 40f, new Vector2(0f, 200f), Color.white);
        _notes = CreateLine(blocker.transform, "ComplaintsText", "suspension.notes", 30f, new Vector2(0f, 120f), NOTE_COLOR);
        _stamp = CreateLine(blocker.transform, "ClosedStamp", "suspension.closed", 120f, new Vector2(0f, 0f), STAMP_COLOR);
        _stamp.fontStyle = FontStyles.Bold;
        _caption = CreateLine(blocker.transform, "SuspensionCaption", "suspension.caption", 24f, new Vector2(0f, -110f), Color.white);

        _reopen = UIFactory.CreateButton(blocker.transform, "ReopenButton", "", 24f, () => GameFlow.Instance.Retry());
        LocalizedText.Attach(_reopen.GetComponentInChildren<TextMeshProUGUI>(), "suspension.reopen");
        UIFactory.SetRect((RectTransform)_reopen.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -200f), new Vector2(240f, 54f));
        ((RectTransform)_reopen.transform).pivot = new Vector2(0.5f, 0.5f);
        _layer.SetActive(false);
    }

    private void HandleState(EGameState state)
    {
        GameFlow flow = GameFlow.Instance;
        if (state == EGameState.NightResult && flow.LastResult.IsCaught)
        {
            PlayAsync().Forget();
            return;
        }

        _stampTween?.Kill();
        _layer.SetActive(false);
    }

    private async UniTaskVoid PlayAsync()
    {
        _layer.SetActive(true);
        _phone.gameObject.SetActive(true);
        AudioDirector.Instance.Play(ESound.PhoneRing);
        _notes.gameObject.SetActive(false);
        _stamp.gameObject.SetActive(false);
        _caption.gameObject.SetActive(false);
        _reopen.gameObject.SetActive(false);

        await UniTask.Delay(TimeSpan.FromSeconds(LINE_SECONDS), cancellationToken: _destroyToken);
        _notes.gameObject.SetActive(true);
        AudioDirector.Instance.Play(ESound.Warning);
        await UniTask.Delay(TimeSpan.FromSeconds(LINE_SECONDS), cancellationToken: _destroyToken);

        _stamp.gameObject.SetActive(true);
        AudioDirector.Instance.Play(ESound.Stamp);
        _stamp.rectTransform.localScale = Vector3.one * STAMP_START_SCALE;
        _stampTween?.Kill();
        _stampTween = _stamp.rectTransform.DOScale(1f, STAMP_SECONDS).SetEase(Ease.InQuad);
        await UniTask.Delay(TimeSpan.FromSeconds(STAMP_SECONDS + LINE_SECONDS), cancellationToken: _destroyToken);

        _caption.gameObject.SetActive(true);
        _reopen.gameObject.SetActive(true);
    }

    private static TextMeshProUGUI CreateLine(Transform parent, string name, string textKey, float size, Vector2 position, Color color)
    {
        TextMeshProUGUI label = UIFactory.CreateText(parent, name, "", size, TextAlignmentOptions.Center);
        LocalizedText.Attach(label, textKey);
        UIFactory.SetRect(label.rectTransform, new Vector2(0.5f, 0.5f), position, new Vector2(1000f, size * 1.6f));
        label.rectTransform.pivot = new Vector2(0.5f, 0.5f);
        label.color = color;
        return label;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
