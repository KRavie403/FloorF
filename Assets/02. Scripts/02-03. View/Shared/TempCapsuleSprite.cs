using UnityEngine;

public static class TempCapsuleSprite
{
    private const int WIDTH = 64;
    private const int HEIGHT = 32;
    private const float PIXELS_PER_UNIT = 160f;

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
        float radius = HEIGHT / 2f;
        for (int y = 0; y < HEIGHT; y++)
        {
            for (int x = 0; x < WIDTH; x++)
            {
                float centerX = Mathf.Clamp(x + 0.5f, radius, WIDTH - radius);
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(centerX, radius));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(radius - distance)));
            }
        }

        texture.Apply();
        Vector4 border = new Vector4(radius, 0f, radius, 0f);
        return Sprite.Create(texture, new Rect(0f, 0f, WIDTH, HEIGHT), new Vector2(0.5f, 0.5f), PIXELS_PER_UNIT, 0, SpriteMeshType.FullRect, border);
    }
}
