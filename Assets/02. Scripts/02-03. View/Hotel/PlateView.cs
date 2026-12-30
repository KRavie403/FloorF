using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class PlateView : MonoBehaviour
{
    private const float CELL_GAP = 0.31f;
    private const float PLATE_SCALE = 0.92f;
    private const float HOVER_SCALE = 1.3f;
    private const float HOVER_FORWARD = -0.15f;
    private const float BAR_Y = -0.31f;
    private const float BAR_WIDTH = 0.9f;
    private const float BAR_HEIGHT = 0.07f;
    private const float SCREW_SIZE = 0.17f;
    private const float SCREW_TURNS = 3f;
    private const float HELD_SCREW_SCALE = 1.35f;
    private const float HELD_WOBBLE_ANGLE = 2.5f;
    private const float HELD_WOBBLE_SPEED = 40f;
    private const float CLOSE_CALL_Y = 0.42f;
    private const float CLOSE_CALL_RISE = 0.35f;
    private const float CLOSE_CALL_SECONDS = 1.1f;
    private const float CLOSE_CALL_PUNCH = 0.18f;
    private const float HOLD_PROMPT_PULSE_SPEED = 5f;
    private const float HOLD_PROMPT_Y = 0.44f;
    private const float HOLD_PROMPT_HEIGHT = 0.36f;
    private const float HOLD_PROMPT_PADDING = 0.16f;
    private const float HOLD_PROMPT_PULSE_SCALE = 0.05f;

    private static readonly Color FRAME_COLOR = new Color(0.55f, 0.42f, 0.18f);
    private static readonly Color WARNING_COLOR = new Color(1f, 0.25f, 0.2f);
    private static readonly Color TRACK_COLOR = new Color(0.24f, 0.14f, 0.07f);
    private static readonly Color PROGRESS_COLOR = new Color(0.95f, 0.74f, 0.3f);
    private static readonly Color CLOSE_CALL_COLOR = new Color(1f, 0.86f, 0.35f);
    private static readonly Color HOLD_BACKING_COLOR = new Color(0.16f, 0.09f, 0.04f);
    private static readonly Color HOLD_TEXT_COLOR = new Color(1f, 0.93f, 0.75f);
    private static readonly Color SCREW_COLOR = new Color(0.86f, 0.68f, 0.32f);
    private static readonly Color SLOT_COLOR = new Color(0.3f, 0.18f, 0.08f);

    private readonly List<PlateCellView> _cells = new List<PlateCellView>();
    private TextMeshPro _warning;
    private Transform _progressRoot;
    private Transform _progressBar;
    private Transform _screw;
    private TextMeshPro _closeCallLabel;
    private TextMeshPro _holdLabel;
    private Transform _holdPrompt;
    private Transform _holdBacking;
    private Sequence _closeCallTween;
    private Vector3 _restPosition;

    private void OnDestroy()
    {
        _closeCallTween?.Kill();
    }

    public void Init(RoomView room)
    {
        _restPosition = transform.localPosition;
        transform.localScale = Vector3.one * PLATE_SCALE;
        WorldFactory.CreateBlock(transform, "PlateFrame", PrimitiveType.Quad, new Vector3(0f, 0f, 0.01f), new Vector3(1.02f, 0.46f, 1f), FRAME_COLOR, false);
        for (int i = 0; i < Plate.LENGTH; i++)
        {
            Vector3 position = new Vector3((i - 1) * CELL_GAP, 0f, 0f);
            Renderer cell = WorldFactory.CreateBlock(transform, $"PlateCell{i}", PrimitiveType.Quad, position, new Vector3(0.29f, 0.38f, 1f), Color.white, true);
            PlateCellView cellView = cell.gameObject.AddComponent<PlateCellView>();
            cellView.Init(room, i);
            _cells.Add(cellView);
        }

        InitProgress();

        _warning = WorldFactory.CreateText(transform, "CaughtWarning", "!", 5f, new Vector3(0.65f, 0.12f, -0.02f), new Vector2(0.4f, 0.6f));
        _warning.color = WARNING_COLOR;
        _warning.fontStyle = FontStyles.Bold;
        _warning.gameObject.SetActive(false);

        _closeCallLabel = WorldFactory.CreateText(transform, "CloseCallText", "", 3.2f, new Vector3(0f, CLOSE_CALL_Y, -0.03f), new Vector2(1.6f, 0.4f));
        WorldFactory.SetDigitFont(_closeCallLabel);
        _closeCallLabel.fontStyle = FontStyles.Bold;
        _closeCallLabel.color = CLOSE_CALL_COLOR;
        _closeCallLabel.outlineWidth = 0.2f;
        _closeCallLabel.outlineColor = new Color32(40, 24, 10, 255);
        _closeCallLabel.gameObject.SetActive(false);

        // A dark plate behind the prompt keeps it readable over lit walls and furniture.
        _holdPrompt = new GameObject("HoldPrompt").transform;
        _holdPrompt.SetParent(transform, false);
        _holdPrompt.localPosition = new Vector3(0f, HOLD_PROMPT_Y, -0.03f);
        _holdBacking = WorldFactory.CreateBlock(_holdPrompt, "HoldBacking", PrimitiveType.Quad, new Vector3(0f, 0f, 0.005f), new Vector3(1f, HOLD_PROMPT_HEIGHT, 1f), HOLD_BACKING_COLOR, false).transform;
        _holdLabel = WorldFactory.CreateText(_holdPrompt, "HoldText", "", 2.2f, Vector3.zero, new Vector2(2f, HOLD_PROMPT_HEIGHT));
        WorldFactory.SetDigitFont(_holdLabel);
        _holdLabel.fontStyle = FontStyles.Bold;
        _holdLabel.color = HOLD_TEXT_COLOR;
        _holdLabel.textWrappingMode = TextWrappingModes.NoWrap;
        _holdPrompt.gameObject.SetActive(false);
    }

    private void InitProgress()
    {
        _progressRoot = new GameObject("UnscrewProgress").transform;
        _progressRoot.SetParent(transform, false);
        _progressRoot.localPosition = new Vector3(0f, BAR_Y, -0.02f);
        WorldFactory.CreateBlock(_progressRoot, "Track", PrimitiveType.Quad, new Vector3(0f, 0f, 0.002f), new Vector3(BAR_WIDTH + 0.04f, BAR_HEIGHT + 0.03f, 1f), TRACK_COLOR, false);
        _progressBar = WorldFactory.CreateBlock(_progressRoot, "Fill", PrimitiveType.Quad, Vector3.zero, new Vector3(BAR_WIDTH, BAR_HEIGHT, 1f), PROGRESS_COLOR, false).transform;

        _screw = new GameObject("Screw").transform;
        _screw.SetParent(_progressRoot, false);
        _screw.localPosition = new Vector3(-BAR_WIDTH / 2f, 0f, -0.01f);
        SpriteRenderer head = new GameObject("ScrewHead").AddComponent<SpriteRenderer>();
        head.transform.SetParent(_screw, false);
        head.sprite = TempCircleSprite.Get();
        head.color = SCREW_COLOR;
        head.transform.localScale = Vector3.one * SCREW_SIZE;
        WorldFactory.CreateBlock(_screw, "ScrewSlot", PrimitiveType.Quad, new Vector3(0f, 0f, -0.005f), new Vector3(SCREW_SIZE * 0.75f, SCREW_SIZE * 0.16f, 1f), SLOT_COLOR, false);
        _progressRoot.gameObject.SetActive(false);
    }

    public void Refresh(Plate current, Plate initial, IReadOnlyList<ECellMark> marks, bool isFirstLocked)
    {
        for (int i = 0; i < _cells.Count; i++)
        {
            bool isChanged = current.GetChar(i) != initial.GetChar(i);
            _cells[i].Refresh(current.GetChar(i), marks[i], isChanged, isFirstLocked && i == 0);
        }
    }

    // While held the screw grows and the plate shakes, so the player feels it turning.
    public void SetUnscrew(float progress, bool isHeld)
    {
        bool isActive = progress >= 0f;
        _progressRoot.gameObject.SetActive(isActive);
        bool isTurning = isActive && isHeld;
        float wobble = isTurning ? Mathf.Sin(Time.time * HELD_WOBBLE_SPEED) * HELD_WOBBLE_ANGLE : 0f;
        transform.localEulerAngles = new Vector3(0f, 0f, wobble);
        _screw.localScale = Vector3.one * (isTurning ? HELD_SCREW_SCALE : 1f);
        RefreshHoldPrompt(isActive && !isHeld);
        if (isActive)
        {
            float amount = Mathf.Clamp01(progress);
            _progressBar.localScale = new Vector3(BAR_WIDTH * amount, BAR_HEIGHT, 1f);
            _progressBar.localPosition = new Vector3((amount - 1f) * BAR_WIDTH / 2f, 0f, 0f);
            _screw.localPosition = new Vector3((amount - 0.5f) * BAR_WIDTH, 0f, -0.01f);
            _screw.localEulerAngles = new Vector3(0f, 0f, -amount * SCREW_TURNS * 360f);
        }
    }

    // Stays above the plate until the player holds it, so the instruction cannot be missed.
    private void RefreshHoldPrompt(bool isWaiting)
    {
        if (_holdPrompt.gameObject.activeSelf != isWaiting)
        {
            _holdPrompt.gameObject.SetActive(isWaiting);
            if (isWaiting)
            {
                _holdLabel.text = Localization.Get("plate.hold");
                float width = _holdLabel.GetPreferredValues(_holdLabel.text).x + HOLD_PROMPT_PADDING * 2f;
                _holdBacking.localScale = new Vector3(width, HOLD_PROMPT_HEIGHT, 1f);
            }
        }

        if (isWaiting)
        {
            _holdPrompt.localScale = Vector3.one * (1f + HOLD_PROMPT_PULSE_SCALE * Mathf.Sin(Time.time * HOLD_PROMPT_PULSE_SPEED));
        }
    }

    public void PlayCloseCall(string text)
    {
        Vector3 start = new Vector3(0f, CLOSE_CALL_Y, -0.03f);
        _closeCallLabel.text = text;
        _closeCallLabel.transform.localPosition = start;
        _closeCallLabel.gameObject.SetActive(true);
        _closeCallTween?.Kill();
        transform.localScale = Vector3.one * PLATE_SCALE;
        _closeCallTween = DOTween.Sequence()
            .Join(transform.DOPunchScale(Vector3.one * CLOSE_CALL_PUNCH, CLOSE_CALL_SECONDS * 0.4f, 6))
            .Join(_closeCallLabel.transform.DOLocalMoveY(start.y + CLOSE_CALL_RISE, CLOSE_CALL_SECONDS).SetEase(Ease.OutQuad))
            .Join(_closeCallLabel.DOFade(0f, CLOSE_CALL_SECONDS).From(1f).SetEase(Ease.InQuad))
            .OnComplete(() => _closeCallLabel.gameObject.SetActive(false));
    }

    public void SetCaught(bool isCaught)
    {
        _warning.gameObject.SetActive(isCaught);
    }

    public void SetHover(bool isHovered)
    {
        transform.localScale = Vector3.one * (isHovered ? PLATE_SCALE * HOVER_SCALE : PLATE_SCALE);
        transform.localPosition = isHovered ? _restPosition + new Vector3(0f, 0f, HOVER_FORWARD) : _restPosition;
    }
}
