using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// Bakes static Korean SDF atlases from the characters used in strings_ko.json
// and links them as fallbacks of the Latin font assets.
public static class KoreanFontBuilder
{
    private const string FONT_FOLDER = "Assets/20. External Assets/TextMesh Pro/Fonts/";
    private const string KOREAN_STRINGS_PATH = "Assets/03. Data/strings_ko.json";
    private const int SAMPLING_SIZE = 48;
    private const int PADDING = 6;
    private const int ATLAS_SIZE = 1024;
    private const int BOLD_WEIGHT_INDEX = 7;
    private const string REGULAR = "GowunBatang-Regular";
    private const string BOLD = "GowunBatang-Bold";
    private const string DISPLAY = "SongMyung-Regular";
    private const string HEADLINE = "NanumMyeongjo-ExtraBold";

    [MenuItem("FloorF/Build Korean Fonts")]
    public static void Build()
    {
        string characters = CollectCharacters();
        TMP_FontAsset regular = CreateStaticAsset(REGULAR, characters);
        TMP_FontAsset bold = CreateStaticAsset(BOLD, characters);
        TMP_FontAsset display = CreateStaticAsset(DISPLAY, characters);
        TMP_FontAsset headline = CreateStaticAsset(HEADLINE, characters);

        TMP_FontWeightPair[] weights = regular.fontWeightTable;
        weights[BOLD_WEIGHT_INDEX].regularTypeface = bold;
        EditorUtility.SetDirty(regular);

        SetFallback("Lora-Regular", regular);
        SetFallback("Lora-Bold", bold);
        SetFallback("Oswald-Bold", bold);
        SetFallback("Limelight-Regular", display);
        SetFallback("PlayfairDisplaySC-Black", headline);
        AssetDatabase.SaveAssets();
        Debug.Log($"Korean fonts built with {characters.Length} characters.");
    }

    private static string CollectCharacters()
    {
        string text = File.ReadAllText(KOREAN_STRINGS_PATH, Encoding.UTF8);
        HashSet<char> seen = new HashSet<char>();
        StringBuilder builder = new StringBuilder();
        foreach (char character in text)
        {
            if (character > 127 && seen.Add(character))
            {
                builder.Append(character);
            }
        }

        return builder.ToString();
    }

    private static TMP_FontAsset CreateStaticAsset(string fontName, string characters)
    {
        string assetPath = $"{FONT_FOLDER}Font_{fontName} SDF.asset";
        if (AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath) != null)
        {
            AssetDatabase.DeleteAsset(assetPath);
        }

        Font font = AssetDatabase.LoadAssetAtPath<Font>($"{FONT_FOLDER}{fontName}.ttf");
        TMP_FontAsset asset = TMP_FontAsset.CreateFontAsset(font, SAMPLING_SIZE, PADDING, GlyphRenderMode.SDFAA, ATLAS_SIZE, ATLAS_SIZE, AtlasPopulationMode.Dynamic, true);
        asset.name = $"Font_{fontName} SDF";
        if (!asset.TryAddCharacters(characters, out string missing))
        {
            Debug.LogWarning($"{fontName} is missing: {missing}");
        }

        asset.atlasPopulationMode = AtlasPopulationMode.Static;
        AssetDatabase.CreateAsset(asset, assetPath);
        Texture2D[] textures = asset.atlasTextures;
        for (int i = 0; i < textures.Length; i++)
        {
            if (textures[i] == null)
            {
                continue;
            }

            textures[i].name = $"{asset.name} Atlas {i}";
            AssetDatabase.AddObjectToAsset(textures[i], asset);
        }

        asset.material.name = $"{asset.name} Material";
        AssetDatabase.AddObjectToAsset(asset.material, asset);
        EditorUtility.SetDirty(asset);
        return asset;
    }

    private static void SetFallback(string latinName, TMP_FontAsset korean)
    {
        TMP_FontAsset latin = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>($"{FONT_FOLDER}Font_{latinName} SDF.asset");
        List<TMP_FontAsset> fallbacks = latin.fallbackFontAssetTable ?? new List<TMP_FontAsset>();
        fallbacks.RemoveAll(fallback => fallback == null);
        if (!fallbacks.Contains(korean))
        {
            fallbacks.Add(korean);
        }

        latin.fallbackFontAssetTable = fallbacks;
        EditorUtility.SetDirty(latin);
    }
}
