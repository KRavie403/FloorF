using UnityEngine;

public static class TempStarSprite
{
    private const int SIZE = 64;
    private const int SAMPLES = 4;
    private const int POINTS = 5;
    private const float OUTER_RADIUS = 0.48f;
    private const float INNER_RADIUS = 0.2f;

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
        for (int y = 0; y < SIZE; y++)
        {
            for (int x = 0; x < SIZE; x++)
            {
                int inside = 0;
                for (int sy = 0; sy < SAMPLES; sy++)
                {
                    for (int sx = 0; sx < SAMPLES; sx++)
                    {
                        float u = (x + (sx + 0.5f) / SAMPLES) / SIZE - 0.5f;
                        float v = (y + (sy + 0.5f) / SAMPLES) / SIZE - 0.5f;
                        inside += IsInsideStar(u, v) ? 1 : 0;
                    }
                }

                texture.SetPixel(x, y, new Color(1f, 0.82f, 0.2f, inside / (float)(SAMPLES * SAMPLES)));
            }
        }

        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, SIZE, SIZE), new Vector2(0.5f, 0.5f), SIZE);
    }

    private static bool IsInsideStar(float u, float v)
    {
        float angle = Mathf.Atan2(v, u) - Mathf.PI / 2f;
        float sector = Mathf.PI * 2f / POINTS;
        float local = Mathf.Repeat(angle, sector) / sector;
        float edge = Mathf.Abs(local - 0.5f) * 2f;
        float radius = Mathf.Lerp(INNER_RADIUS, OUTER_RADIUS, edge);
        return Mathf.Sqrt(u * u + v * v) <= radius;
    }
}
