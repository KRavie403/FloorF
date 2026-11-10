using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_DigitPicker : MonoBehaviour
{
    private const int DIGIT_COUNT = 10;
    private const int COLUMNS = 5;
    private const float BUTTON_SIZE = 40f;
    private const float GAP = 2f;
    private const float PADDING = 28f;
    private const float PANEL_WIDTH = COLUMNS * (BUTTON_SIZE + GAP) - GAP + PADDING * 2f;
    private const float TITLE_HEIGHT = 82f;
    private const float PANEL_HEIGHT = 3 * (BUTTON_SIZE + GAP) - GAP + TITLE_HEIGHT + PADDING;

    private const float BOARD_SLICE_SCALE = 3.4f;
    private const string PAPER_MARK_COLOR = "#B8321E";
    private const string BOARD_MARK_COLOR = "#FFC832";

    private static readonly Color CURRENT_COLOR = new Color(0.85f, 0.65f, 0.15f, 1f);

    private readonly List<Button> _digitButtons = new List<Button>();
    private GameObject _layer;
    private RectTransform _root;
    private RectTransform _panel;
    private TextMeshProUGUI _title;
    private Button _restoreButton;
    private int _roomIndex;
    private int _position;
    private string _markColor = PAPER_MARK_COLOR;

    private void OnEnable()
    {
        GameFlow.Instance.OnDigitPickRequested += Open;
        GameFlow.Instance.OnStateChanged += CloseOnStateChange;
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
        Image blocker = UIFactory.CreatePanel(transform, "PickerBlocker", new Color(0f, 0f, 0f, 0.25f));
        UIFactory.Stretch(blocker.rectTransform);
        _layer = blocker.gameObject;
        _root = blocker.rectTransform;
        Button closeArea = _layer.AddComponent<Button>();
        closeArea.transition = Selectable.Transition.None;
        closeArea.onClick.AddListener(Close);

        Image panel = UIFactory.CreatePanel(_root, "DigitPanel", UIFactory.PANEL_COLOR);
        _panel = panel.rectTransform;
        _panel.anchorMin = Vector2.zero;
        _panel.anchorMax = Vector2.zero;
        _panel.pivot = new Vector2(0.5f, 0f);
        _panel.sizeDelta = new Vector2(PANEL_WIDTH, PANEL_HEIGHT);

        _title = UIFactory.CreateText(_panel, "DigitTitle", "", 18f, TextAlignmentOptions.Top);
        _title.margin = new Vector4(PADDING, PADDING - 4f, PADDING, 0f);
        if (boardSprite != null)
        {
            panel.sprite = boardSprite;
            panel.type = Image.Type.Sliced;
            panel.pixelsPerUnitMultiplier = BOARD_SLICE_SCALE;
            panel.color = Color.white;
            _title.color = UIFactory.CREAM_COLOR;
            _markColor = BOARD_MARK_COLOR;
        }
        else if (UIFactory.SetPanelSkin(panel))
        {
            _title.color = UIFactory.INK_COLOR;
        }

        for (int digit = 0; digit < DIGIT_COUNT; digit++)
        {
            char value = (char)('0' + digit);
            Button button = UIFactory.CreateButton(_panel, $"Digit{digit}", value.ToString(), 20f, () => Pick(value));
            UIFactory.SetRoundSkin(button);
            PlaceButton(button, digit % COLUMNS, digit / COLUMNS);
            _digitButtons.Add(button);
        }

        _restoreButton = UIFactory.CreateButton(_panel, "DigitF", Plate.FLOOR_F.ToString(), 20f, () => Pick(Plate.FLOOR_F));
        UIFactory.SetRoundSkin(_restoreButton);
        PlaceButton(_restoreButton, 2, 2);
        _layer.SetActive(false);
    }

    private void Open(int roomIndex, int position, Vector2 screenPosition)
    {
        _roomIndex = roomIndex;
        _position = position;
        Room room = GameFlow.Instance.State.Rooms[roomIndex];
        char current = room.CurrentPlate.GetChar(position);
        bool isInitialF = room.InitialPlate.GetChar(position) == Plate.FLOOR_F;

        _title.text = BuildTitle(room.CurrentPlate, position);
        for (int i = 0; i < _digitButtons.Count; i++)
        {
            bool isCurrent = current == (char)('0' + i);
            _digitButtons[i].GetComponent<Image>().color = isCurrent ? CURRENT_COLOR : UIFactory.ButtonColor;
        }

        _restoreButton.gameObject.SetActive(isInitialF);
        float height = isInitialF ? PANEL_HEIGHT : PANEL_HEIGHT - BUTTON_SIZE - GAP;
        _panel.sizeDelta = new Vector2(PANEL_WIDTH, height);
        _restoreButton.GetComponent<Image>().color = current == Plate.FLOOR_F ? CURRENT_COLOR : UIFactory.ButtonColor;

        _layer.SetActive(true);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(_root, screenPosition, null, out Vector2 local);
        Vector2 size = _root.rect.size;
        Vector2 anchored = local + size * 0.5f + new Vector2(0f, 24f);
        anchored.x = Mathf.Clamp(anchored.x, PANEL_WIDTH / 2f, size.x - PANEL_WIDTH / 2f);
        anchored.y = Mathf.Clamp(anchored.y, 0f, size.y - height);
        _panel.anchoredPosition = anchored;
    }

    private void Pick(char value)
    {
        GameFlow.Instance.StartUnscrew(_roomIndex, _position, value);
        Close();
    }

    private void Close()
    {
        _layer.SetActive(false);
    }

    private void CloseOnStateChange(EGameState state)
    {
        Close();
    }

    private string BuildTitle(Plate plate, int position)
    {
        string digits = "";
        for (int i = 0; i < Plate.LENGTH; i++)
        {
            char value = plate.GetChar(i);
            digits += i == position ? $"<color={_markColor}><u>{value}</u></color>" : value.ToString();
        }

        return $"<size=28><b>{digits}</b></size>\n<size=12>{Localization.Get("picker.hint")}</size>";
    }

    private static void PlaceButton(Button button, int column, int row)
    {
        RectTransform rect = (RectTransform)button.transform;
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(BUTTON_SIZE, BUTTON_SIZE);
        rect.anchoredPosition = new Vector2(PADDING + column * (BUTTON_SIZE + GAP), -TITLE_HEIGHT - row * (BUTTON_SIZE + GAP));
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnDigitPickRequested -= Open;
        GameFlow.Instance.OnStateChanged -= CloseOnStateChange;
    }
}
