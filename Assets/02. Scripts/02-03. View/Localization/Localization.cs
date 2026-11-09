using System;
using System.Collections.Generic;
using UnityEngine;

public class Localization : POCOSingleton<Localization>
{
    private const string LANGUAGE_KEY = "FloorF.Language";

    public Action OnLanguageChanged;

    private readonly Dictionary<string, string> _englishTexts = new Dictionary<string, string>();
    private readonly Dictionary<string, string> _koreanTexts = new Dictionary<string, string>();

    public ELanguage Language { get; private set; } = ELanguage.English;

    public void Init(TextAsset englishJson, TextAsset koreanJson)
    {
        LoadTable(englishJson, _englishTexts);
        LoadTable(koreanJson, _koreanTexts);
        ELanguage systemLanguage = Application.systemLanguage == SystemLanguage.Korean ? ELanguage.Korean : ELanguage.English;
        int saved = PlayerPrefs.GetInt(LANGUAGE_KEY, (int)systemLanguage);
        Language = saved == (int)ELanguage.Korean ? ELanguage.Korean : ELanguage.English;
    }

    public void SetLanguage(ELanguage language)
    {
        if (language == Language)
        {
            return;
        }

        Language = language;
        PlayerPrefs.SetInt(LANGUAGE_KEY, (int)language);
        PlayerPrefs.Save();
        OnLanguageChanged?.Invoke();
    }

    public void SetNextLanguage()
    {
        SetLanguage(Language == ELanguage.English ? ELanguage.Korean : ELanguage.English);
    }

    public static string Get(string key)
    {
        return Instance.GetText(key);
    }

    public static string Format(string key, params object[] args)
    {
        return string.Format(Instance.GetText(key), args);
    }

    private string GetText(string key)
    {
        Dictionary<string, string> texts = Language == ELanguage.Korean ? _koreanTexts : _englishTexts;
        if (texts.TryGetValue(key, out string text))
        {
            return text;
        }

        if (_englishTexts.TryGetValue(key, out text))
        {
            return text;
        }

        return key;
    }

    private static void LoadTable(TextAsset json, Dictionary<string, string> texts)
    {
        texts.Clear();
        if (json == null)
        {
            return;
        }

        LocalizationTable table = JsonUtility.FromJson<LocalizationTable>(json.text);
        foreach (LocalizationEntry entry in table.Entries)
        {
            texts[entry.Key] = entry.Text;
        }
    }
}
