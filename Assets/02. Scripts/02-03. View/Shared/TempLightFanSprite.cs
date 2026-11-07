using UnityEngine;

public static class TempLightFanSprite
{
    private const int WIDTH = 96;
    private const int HEIGHT = 48;
    private const float TOP_HALF_WIDTH = 0.2f;
    private const float BOTTOM_HALF_WIDTH = 0.5f;
    private const float EDGE_SOFTNESS = 0.08f;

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
            float halfWidth = Mathf.Lerp(BOTTOM_HALF_WIDTH, TOP_HALF_WIDTH, v);
            float fade = Mathf.Lerp(0.1f, 1f, v * v);
            for (int x = 0; x < WIDTH; x++)
            {
                float u = Mathf.Abs((x + 0.5f) / WIDTH - 0.5f);
                float edge = Mathf.Clamp01((halfWidth - u) / EDGE_SOFTNESS);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, edge * fade));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, WIDTH, HEIGHT), new Vector2(0.5f, 1f), WIDTH);
    }
}
