using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PlateView : MonoBehaviour
{
    private const float CELL_GAP = 0.31f;
    private const float HOVER_SCALE = 1.3f;
    private const float HOVER_FORWARD = -0.15f;

    private static readonly Color FRAME_COLOR = new Color(0.55f, 0.42f, 0.18f);
    private static readonly Color WARNING_COLOR = new Color(1f, 0.25f, 0.2f);
    private static readonly Color PROGRESS_COLOR = new Color(0.3f, 0.85f, 1f);

    private readonly List<PlateCellView> _cells = new List<PlateCellView>();
    private TextMeshPro _warning;
    private Transform _progressBar;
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

        Renderer bar = WorldFactory.CreateBlock(transform, "UnscrewProgress", PrimitiveType.Quad, new Vector3(0f, -0.3f, -0.02f), new Vector3(1f, 0.08f, 1f), PROGRESS_COLOR, false);
        _progressBar = bar.transform;
        _progressBar.gameObject.SetActive(false);

        _warning = WorldFactory.CreateText(transform, "CaughtWarning", "!", 5f, new Vector3(0.65f, 0.12f, -0.02f), new Vector2(0.4f, 0.6f));
        _warning.color = WARNING_COLOR;
        _warning.fontStyle = FontStyles.Bold;
        _warning.gameObject.SetActive(false);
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
        _progressBar.gameObject.SetActive(isActive);
        if (isActive)
        {
            _progressBar.localScale = new Vector3(Mathf.Clamp01(progress), 0.08f, 1f);
            _progressBar.localPosition = new Vector3((Mathf.Clamp01(progress) - 1f) / 2f, -0.3f, -0.02f);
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
