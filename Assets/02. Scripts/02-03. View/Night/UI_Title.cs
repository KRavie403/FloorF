using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_Title : MonoBehaviour
{
    private const float FADE_SECONDS = 0.6f;
    private const float TITLE_ASPECT = 1376f / 768f;
    private const float LOGO_WIDTH = 336f;
    private const float BREATH_SCALE = 1.04f;
    private const float BREATH_SECONDS = 1.2f;

    private static readonly Color TITLE_COLOR = new Color(1f, 0.93f, 0.75f);

    private GameObject _layer;
    private CanvasGroup _group;
    private Tween _fadeTween;
    private Tween _breathTween;
    private RectTransform _start;

    private void OnEnable()
    {
        GameFlow.Instance.OnStateChanged += HandleState;
    }

    private void OnDisable()
    {
        _fadeTween?.Kill();
        _breathTween?.Kill();
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init(Sprite titleSprite, Sprite logoSprite)
    {
        Image blocker = UIFactory.CreatePanel(transform, "TitleLayer", UI_Opening.BLACK);
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;
        _group = _layer.AddComponent<CanvasGroup>();

        Image background = UIFactory.CreatePanel(_layer.transform, "TitleBackground", Color.white);
        UIFactory.Stretch(background.rectTransform);
        background.sprite = titleSprite;
        background.raycastTarget = false;
        background.gameObject.SetActive(titleSprite != null);
        AspectRatioFitter fitter = background.gameObject.AddComponent<AspectRatioFitter>();
        fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fitter.aspectRatio = TITLE_ASPECT;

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

        Button start = UIFactory.CreateButton(content, "StartButton", "Open the hotel", 30f, StartGame);
        _start = (RectTransform)start.transform;
        UIFactory.SetRect((RectTransform)start.transform, new Vector2(0f, 1f), new Vector2(96f, subtitleY - 95f), new Vector2(300f, 90f));

    }

    private void HandleState(EGameState state)
    {
        _fadeTween?.Kill();
        if (state == EGameState.Title)
        {
            _layer.SetActive(true);
            _group.alpha = 1f;
            _group.blocksRaycasts = true;
            StartBreath();
            return;
        }

        if (_layer.activeSelf)
        {
            _group.blocksRaycasts = false;
            _fadeTween = _group.DOFade(0f, FADE_SECONDS).OnComplete(() => _layer.SetActive(false));
        }
    }

    private void StartBreath()
    {
        _breathTween?.Kill();
        _start.localScale = Vector3.one;
        _breathTween = _start.DOScale(BREATH_SCALE, BREATH_SECONDS).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
    }

    private void StartGame()
    {
        _breathTween?.Kill();
        GameFlow.Instance.StartOpening();
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnStateChanged -= HandleState;
    }
}
