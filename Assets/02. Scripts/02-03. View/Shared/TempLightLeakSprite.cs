using UnityEngine;

public static class TempLightLeakSprite
{
    private const int WIDTH = 64;
    private const int HEIGHT = 32;
    private const float HALF_WIDTH = 0.46f;
    private const float EDGE_SOFTNESS = 0.05f;

    private static Sprite _sprite;

    public static Sprite Get()
    {
        if (_sprite == null)
        {
            _sprite = Create();
        }

        return _sprite;
    }

    private static Sprite Create()
    {
        Texture2D texture = new Texture2D(WIDTH, HEIGHT, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < HEIGHT; y++)
        {
            float v = (y + 0.5f) / HEIGHT;
            for (int x = 0; x < WIDTH; x++)
            {
                float u = Mathf.Abs((x + 0.5f) / WIDTH - 0.5f);
                float edge = Mathf.Clamp01((HALF_WIDTH - u) / EDGE_SOFTNESS);
                float fade = Mathf.Lerp(0.15f, 1f, v);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, edge * fade));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, WIDTH, HEIGHT), new Vector2(0.5f, 1f), WIDTH);
    }
}
