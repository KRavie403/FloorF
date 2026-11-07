using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_GuestQueue : MonoBehaviour
{
    private const int MAX_COLUMNS = 8;
    private const float CARD_WIDTH = 108f;
    private const float ONE_ROW_HEIGHT = 104f;
    private const float TWO_ROW_HEIGHT = 52f;
    private const float SPACING = 6f;

    private readonly List<UI_GuestCard> _cards = new List<UI_GuestCard>();
    private GridLayoutGroup _grid;

    private void OnEnable()
    {
        GameFlow.Instance.OnNightStarted += InitCards;
        GameFlow.Instance.OnHotelChanged += RefreshCards;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init()
    {
        _grid = gameObject.AddComponent<GridLayoutGroup>();
        _grid.childAlignment = TextAnchor.MiddleCenter;
        _grid.spacing = new Vector2(SPACING, SPACING);
        _grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
    }

    private void InitCards()
    {
        foreach (UI_GuestCard card in _cards)
        {
            Destroy(card.gameObject);
        }

        _cards.Clear();
        List<GuestDef> guests = GameFlow.Instance.Night.Guests;
        bool isTwoRows = guests.Count > MAX_COLUMNS;
        _grid.constraintCount = Mathf.Min(guests.Count, MAX_COLUMNS);
        _grid.cellSize = new Vector2(CARD_WIDTH, isTwoRows ? TWO_ROW_HEIGHT : ONE_ROW_HEIGHT);
        for (int i = 0; i < guests.Count; i++)
        {
            RectTransform rect = UIFactory.CreateRect(transform, $"GuestCard{i + 1}");
            UI_GuestCard card = rect.gameObject.AddComponent<UI_GuestCard>();
            card.Init(i, guests[i], isTwoRows ? 15f : 20f);
            _cards.Add(card);
        }
    }

    private void RefreshCards()
    {
        HotelState state = GameFlow.Instance.State;
        for (int i = 0; i < _cards.Count; i++)
        {
            int roomIndex = state.GuestRooms[i];
            string roomText = roomIndex == HotelState.UNASSIGNED ? "" : state.Rooms[roomIndex].CurrentPlate.Text;
            _cards[i].Refresh(roomText);
        }
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnNightStarted -= InitCards;
        GameFlow.Instance.OnHotelChanged -= RefreshCards;
    }
}
