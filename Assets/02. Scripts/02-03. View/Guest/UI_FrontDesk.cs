using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_FrontDesk : MonoBehaviour
{
    private const float CURRENT_WIDTH = 240f;
    private const float NEXT_WIDTH = 190f;
    private const float CARD_GAP = 14f;

    private UI_GuestCard _current;
    private UI_GuestCard _next;
    private TextMeshProUGUI _remaining;

    public RectTransform CurrentCard => (RectTransform)_current.transform;

    private void OnEnable()
    {
        GameFlow.Instance.OnHotelChanged += RefreshDesk;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }
    }

    public void Init(Sprite cardSprite, GuestPortraits portraits)
    {
        _current = CreateCard("CurrentGuestCard", "Now", new Vector2(-CURRENT_WIDTH / 2f - CARD_GAP / 2f, 0f), new Vector2(CURRENT_WIDTH, 104f), 24f, cardSprite, portraits);
        _next = CreateCard("NextGuestCard", "Next", new Vector2(NEXT_WIDTH / 2f + CARD_GAP / 2f, -8f), new Vector2(NEXT_WIDTH, 82f), 18f, cardSprite, portraits);
        _remaining = UIFactory.CreateText(transform, "GuestsLeftText", "", 18f, TextAlignmentOptions.Right);
        UIFactory.SetRect(_remaining.rectTransform, new Vector2(1f, 0.5f), new Vector2(-12f, 0f), new Vector2(200f, 40f));
    }

    private UI_GuestCard CreateCard(string name, string tag, Vector2 position, Vector2 size, float fontSize, Sprite cardSprite, GuestPortraits portraits)
    {
        RectTransform rect = UIFactory.CreateRect(transform, name);
        UIFactory.SetRect(rect, new Vector2(0.5f, 0.5f), position, size);
        UI_GuestCard card = rect.gameObject.AddComponent<UI_GuestCard>();
        card.Init(tag, fontSize, cardSprite, portraits);
        return card;
    }

    private void RefreshDesk()
    {
        HotelState state = GameFlow.Instance.State;
        List<GuestDef> guests = state.Night.Guests;
        int current = state.NextGuestIndex;
        int next = current >= 0 && current + 1 < guests.Count ? current + 1 : -1;
        _current.SetGuest(current, current >= 0 ? guests[current] : null, true);
        _next.SetGuest(next, next >= 0 ? guests[next] : null, false);
        int left = current >= 0 ? guests.Count - current : 0;
        _remaining.text = $"Guests waiting\n<size=28><b>{left}</b></size>";
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnHotelChanged -= RefreshDesk;
    }
}
