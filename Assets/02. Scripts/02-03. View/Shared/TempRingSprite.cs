using UnityEngine;

public static class TempRingSprite
{
    private const int SIZE = 256;
    private const float THICKNESS = 6f;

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
        Texture2D texture = new Texture2D(SIZE, SIZE, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        float half = SIZE / 2f;
        for (int y = 0; y < SIZE; y++)
        {
            for (int x = 0; x < SIZE; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(half, half));
                float outer = Mathf.Clamp01(half - 1f - distance);
                float inner = Mathf.Clamp01(distance - (half - 1f - THICKNESS));
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Min(outer, inner)));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, SIZE, SIZE), new Vector2(0.5f, 0.5f), SIZE);
    }
}
