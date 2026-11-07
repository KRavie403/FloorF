using TMPro;
using UnityEngine;

public static class WorldFactory
{
    private static readonly int BASE_COLOR_ID = Shader.PropertyToID("_BaseColor");
    private static MaterialPropertyBlock _block;

    public static Renderer CreateBlock(Transform parent, string name, PrimitiveType shape, Vector3 position, Vector3 scale, Color color, bool hasCollider)
    {
        GameObject block = GameObject.CreatePrimitive(shape);
        block.name = name;
        block.transform.SetParent(parent, false);
        block.transform.localPosition = position;
        block.transform.localScale = scale;
        if (!hasCollider)
        {
            Object.Destroy(block.GetComponent<Collider>());
        }

        Renderer renderer = block.GetComponent<Renderer>();
        SetColor(renderer, color);
        return renderer;
    }

    public static TextMeshPro CreateText(Transform parent, string name, string text, float size, Vector3 position, Vector2 area)
    {
        GameObject target = new GameObject(name);
        target.transform.SetParent(parent, false);
        target.transform.localPosition = position;
        TextMeshPro label = target.AddComponent<TextMeshPro>();
        label.rectTransform.sizeDelta = area;
        label.text = text;
        label.fontSize = size;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        return label;
    }

    public static void SetColor(Renderer renderer, Color color)
    {
        if (_block is null)
        {
            _block = new MaterialPropertyBlock();
        }

        renderer.GetPropertyBlock(_block);
        _block.SetColor(BASE_COLOR_ID, color);
        renderer.SetPropertyBlock(_block);
    }
}
