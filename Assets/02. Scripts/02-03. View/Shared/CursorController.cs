using UnityEngine;

public class CursorController : MonoBehaviourSingleton<CursorController>
{
    // Tip positions inside the 64x64 cursor images.
    private static readonly Vector2 ARROW_HOTSPOT = new Vector2(2f, 2f);
    private static readonly Vector2 POINT_HOTSPOT = new Vector2(5f, 2f);
    private static readonly Vector2 SCREWDRIVER_HOTSPOT = new Vector2(5f, 2f);

    private Texture2D _arrowTexture;
    private Texture2D _pointTexture;
    private Texture2D _screwdriverTexture;
    private DragController _drag;
    private ECursor _hoverCursor = ECursor.Arrow;
    private ECursor _shownCursor = ECursor.Arrow;

    private void LateUpdate()
    {
        ECursor cursor = GetWantedCursor();
        if (cursor != _shownCursor)
        {
            SetShownCursor(cursor);
        }
    }

    public void Init(DragController drag, Texture2D arrowTexture, Texture2D pointTexture, Texture2D screwdriverTexture)
    {
        _drag = drag;
        _arrowTexture = arrowTexture;
        _pointTexture = pointTexture;
        _screwdriverTexture = screwdriverTexture;
        SetShownCursor(ECursor.Arrow);
    }

    public void SetHover(ECursor cursor)
    {
        _hoverCursor = cursor;
    }

    public void ClearHover(ECursor cursor)
    {
        if (_hoverCursor == cursor)
        {
            _hoverCursor = ECursor.Arrow;
        }
    }

    private ECursor GetWantedCursor()
    {
        if (_drag.IsDragging)
        {
            return ECursor.Point;
        }

        return GameFlow.Instance.IsPlanning ? _hoverCursor : ECursor.Arrow;
    }

    private void SetShownCursor(ECursor cursor)
    {
        _shownCursor = cursor;
        switch (cursor)
        {
            case ECursor.Point:
                Cursor.SetCursor(_pointTexture, POINT_HOTSPOT, CursorMode.Auto);
                break;
            case ECursor.Screwdriver:
                Cursor.SetCursor(_screwdriverTexture, SCREWDRIVER_HOTSPOT, CursorMode.Auto);
                break;
            default:
                Cursor.SetCursor(_arrowTexture, ARROW_HOTSPOT, CursorMode.Auto);
                break;
        }
    }
}
