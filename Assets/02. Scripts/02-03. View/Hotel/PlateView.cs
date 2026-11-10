using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlateView : MonoBehaviour
{
    private const float CELL_GAP = 0.31f;
    private const float HOVER_SCALE = 1.3f;
    private const float HOVER_FORWARD = -0.15f;
    private const float BAR_Y = -0.31f;
    private const float BAR_WIDTH = 0.9f;
    private const float BAR_HEIGHT = 0.07f;
    private const float SCREW_SIZE = 0.17f;
    private const float SCREW_TURNS = 3f;

    private static readonly Color FRAME_COLOR = new Color(0.55f, 0.42f, 0.18f);
    private static readonly Color WARNING_COLOR = new Color(1f, 0.25f, 0.2f);
    private static readonly Color TRACK_COLOR = new Color(0.24f, 0.14f, 0.07f);
    private static readonly Color PROGRESS_COLOR = new Color(0.95f, 0.74f, 0.3f);
    private static readonly Color SCREW_COLOR = new Color(0.86f, 0.68f, 0.32f);
    private static readonly Color SLOT_COLOR = new Color(0.3f, 0.18f, 0.08f);

    private readonly List<PlateCellView> _cells = new List<PlateCellView>();
    private TextMeshPro _warning;
    private Transform _progressRoot;
    private Transform _progressBar;
    private Transform _screw;
    private Vector3 _restPosition;

    public void Init(RoomView room)
    {
        _restPosition = transform.localPosition;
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

    public void SetUnscrew(float progress)
    {
        bool isActive = progress >= 0f;
        _progressRoot.gameObject.SetActive(isActive);
        if (isActive)
        {
            float amount = Mathf.Clamp01(progress);
            _progressBar.localScale = new Vector3(BAR_WIDTH * amount, BAR_HEIGHT, 1f);
            _progressBar.localPosition = new Vector3((amount - 1f) * BAR_WIDTH / 2f, 0f, 0f);
            _screw.localPosition = new Vector3((amount - 0.5f) * BAR_WIDTH, 0f, -0.01f);
            _screw.localEulerAngles = new Vector3(0f, 0f, -amount * SCREW_TURNS * 360f);
        }
    }

    public void SetCaught(bool isCaught)
    {
        _warning.gameObject.SetActive(isCaught);
    }

    public void SetHover(bool isHovered)
    {
        transform.localScale = isHovered ? Vector3.one * HOVER_SCALE : Vector3.one;
        transform.localPosition = isHovered ? _restPosition + new Vector3(0f, 0f, HOVER_FORWARD) : _restPosition;
    }
}
