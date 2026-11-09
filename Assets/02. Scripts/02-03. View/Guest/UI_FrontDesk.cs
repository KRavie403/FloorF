using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_FrontDesk : MonoBehaviour
{
    private const float CURRENT_WIDTH = 240f;
    private const float NEXT_WIDTH = 190f;
    private const float CARD_GAP = 14f;
    private const float NEXT_TEXT_DROP = 3f;
    private const float PLAQUE_WIDTH = 110f;
    private const float PLAQUE_HEIGHT = 60f;
    private const float PLAQUE_BORDER_SCALE = 1.5f;

    private UI_GuestCard _current;
    private UI_GuestCard _next;
    private TextMeshProUGUI _remaining;
    private GameObject _plaque;

    public RectTransform CurrentCard => (RectTransform)_current.transform;

    private void OnEnable()
    {
        GameFlow.Instance.OnHotelChanged += RefreshDesk;
        Localization.Instance.OnLanguageChanged += RefreshDesk;
    }

    private void OnDisable()
    {
        if (GameFlow.HasInstance)
        {
            UnsubscribeFlow();
        }

        if (Localization.HasInstance)
        {
            UnsubscribeLanguage();
        }
    }

    public void Init(Sprite cardSprite, GuestPortraits portraits, bool isOnCounter)
    {
        _current = CreateCard("CurrentGuestCard", "desk.now", new Vector2(-CURRENT_WIDTH / 2f - CARD_GAP / 2f, 0f), new Vector2(CURRENT_WIDTH, 104f), 24f, cardSprite, portraits);
        _next = CreateCard("NextGuestCard", "desk.next", new Vector2(NEXT_WIDTH / 2f + CARD_GAP / 2f, -8f), new Vector2(NEXT_WIDTH, 82f), 15f, cardSprite, portraits);
        _next.SetTextDrop(NEXT_TEXT_DROP);
        Image plaque = UIFactory.CreatePlaque(transform, "GuestsWaitingPlaque");
        _plaque = plaque.gameObject;
        UIFactory.SetRect(plaque.rectTransform, new Vector2(1f, 0.5f), new Vector2(-40f, -10f), new Vector2(PLAQUE_WIDTH, PLAQUE_HEIGHT));
        plaque.pixelsPerUnitMultiplier *= PLAQUE_BORDER_SCALE;
        TextMeshProUGUI caption = UIFactory.CreateText(plaque.transform, "GuestsWaitingLabel", "", 17f, TextAlignmentOptions.Right);
        LocalizedText.Attach(caption, "desk.waiting");
        caption.rectTransform.anchorMin = new Vector2(0f, 0.5f);
        caption.rectTransform.anchorMax = new Vector2(0f, 0.5f);
        caption.rectTransform.pivot = new Vector2(1f, 0.5f);
        caption.rectTransform.sizeDelta = new Vector2(110f, PLAQUE_HEIGHT);
        caption.rectTransform.anchoredPosition = new Vector2(-8f, 0f);
        caption.lineSpacing = -20f;
        caption.color = UIFactory.CREAM_COLOR;
        caption.fontStyle = FontStyles.Bold;
        if (isOnCounter)
        {
            _next.SetTagColor(UIFactory.INK_COLOR);
        }
        _remaining = UIFactory.CreateText(plaque.transform, "GuestsLeftText", "", 30f, TextAlignmentOptions.Center);
        _remaining.margin = new Vector4(20f, 8f, 20f, 8f);
        _remaining.enableAutoSizing = true;
        _remaining.fontSizeMin = 14f;
        _remaining.fontSizeMax = 20f;
        _remaining.color = UIFactory.CREAM_COLOR;
        UIFactory.SetDigitFont(_remaining);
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
        _remaining.text = left.ToString();
        _plaque.SetActive(left > 0);
    }

    private void UnsubscribeLanguage()
    {
        Localization.Instance.OnLanguageChanged -= RefreshDesk;
    }

    private void UnsubscribeFlow()
    {
        GameFlow.Instance.OnHotelChanged -= RefreshDesk;
    }
}
