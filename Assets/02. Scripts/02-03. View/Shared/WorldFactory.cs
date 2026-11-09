using TMPro;
using UnityEngine;

public static class WorldFactory
{
    private static readonly int BASE_COLOR_ID = Shader.PropertyToID("_BaseColor");
    private static readonly int SMOOTHNESS_ID = Shader.PropertyToID("_Smoothness");
    private static readonly int EMISSION_ID = Shader.PropertyToID("_EmissionColor");
    private static MaterialPropertyBlock _block;
    private static Material _blockMaterial;
    private static TMP_FontAsset _digitFont;

    public static void Init(Material blockMaterial, TMP_FontAsset digitFont)
    {
        _blockMaterial = blockMaterial;
        _digitFont = digitFont;
    }

    public static void SetDigitFont(TMP_Text label)
    {
        if (_digitFont != null)
        {
            label.font = _digitFont;
        }
    }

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
        if (_blockMaterial != null)
        {
            renderer.sharedMaterial = _blockMaterial;
        }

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

    public static Transform CreateModel(Transform parent, string name, GameObject model, Vector3 bottomCenter, float height, float yaw)
    {
        Transform wrapper = new GameObject(name).transform;
        wrapper.SetParent(parent, false);
        wrapper.localRotation = Quaternion.Euler(0f, yaw, 0f);
        GameObject instance = Object.Instantiate(model, wrapper, false);
        instance.name = model.name;

        Bounds bounds = GetBounds(instance);
        float scale = height / Mathf.Max(bounds.size.y, 0.0001f);
        wrapper.localScale = Vector3.one * scale;

        bounds = GetBounds(instance);
        Vector3 target = parent.TransformPoint(bottomCenter);
        Vector3 current = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        wrapper.position += target - current;
        return wrapper;
    }

    public static Transform CreateModelFitted(Transform parent, string name, GameObject model, Vector3 bottomCenter, Vector3 size, float yaw = 0f)
    {
        return CreateModelFitted(parent, name, model, bottomCenter, size, new Vector3(0f, yaw, 0f));
    }

    public static Transform CreateModelFitted(Transform parent, string name, GameObject model, Vector3 bottomCenter, Vector3 size, Vector3 rotation)
    {
        Transform wrapper = new GameObject(name).transform;
        wrapper.SetParent(parent, false);
        GameObject instance = Object.Instantiate(model, wrapper, false);
        instance.name = model.name;
        instance.transform.localRotation = Quaternion.Euler(rotation);

        Bounds bounds = GetBounds(instance);
        wrapper.localScale = new Vector3(size.x / Mathf.Max(bounds.size.x, 0.0001f), size.y / Mathf.Max(bounds.size.y, 0.0001f), size.z / Mathf.Max(bounds.size.z, 0.0001f));

        bounds = GetBounds(instance);
        Vector3 target = parent.TransformPoint(bottomCenter);
        Vector3 current = new Vector3(bounds.center.x, bounds.min.y, bounds.center.z);
        wrapper.position += target - current;
        return wrapper;
    }

    public static void SetGlow(Renderer renderer, Color color)
    {
        if (_block is null)
        {
            _block = new MaterialPropertyBlock();
        }

        renderer.GetPropertyBlock(_block);
        _block.SetColor(EMISSION_ID, color);
        renderer.SetPropertyBlock(_block);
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

    public static void SetMatte(Renderer renderer)
    {
        if (_block is null)
        {
            _block = new MaterialPropertyBlock();
        }

        renderer.GetPropertyBlock(_block);
        _block.SetFloat(SMOOTHNESS_ID, 0f);
        renderer.SetPropertyBlock(_block);
    }

    private static Bounds GetBounds(GameObject target)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers.Length > 0 ? renderers[0].bounds : new Bounds(target.transform.position, Vector3.zero);
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }
}
