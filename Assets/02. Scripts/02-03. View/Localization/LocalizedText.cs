using TMPro;
using UnityEngine;

public class LocalizedText : MonoBehaviour
{
    private TMP_Text _text;
    private string _key;
    private string _format;
    private bool _isSubscribed;

    private void OnEnable()
    {
        Localization.Instance.OnLanguageChanged += RefreshText;
        _isSubscribed = true;
        RefreshText();
    }

    private void OnDisable()
    {
        if (_isSubscribed && Localization.HasInstance)
        {
            UnsubscribeLanguage();
        }
    }

    public static LocalizedText Attach(TMP_Text text, string key, string format = null)
    {
        LocalizedText localized = text.GetComponent<LocalizedText>();
        if (localized == null)
        {
            localized = text.gameObject.AddComponent<LocalizedText>();
        }

        localized.SetKey(text, key, format);
        return localized;
    }

    public void SetKey(TMP_Text text, string key, string format = null)
    {
        _text = text;
        _key = key;
        _format = format;
        RefreshText();
    }

    private void RefreshText()
    {
        if (_text == null || string.IsNullOrEmpty(_key))
        {
            return;
        }

        string value = Localization.Get(_key);
        _text.text = string.IsNullOrEmpty(_format) ? value : string.Format(_format, value);
    }

    private void UnsubscribeLanguage()
    {
        Localization.Instance.OnLanguageChanged -= RefreshText;
        _isSubscribed = false;
    }
}
