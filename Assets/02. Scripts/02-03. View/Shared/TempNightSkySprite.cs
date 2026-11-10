using UnityEngine;

public static class TempNightSkySprite
{
    private const int WIDTH = 1024;
    private const int HEIGHT = 512;
    private const int STAR_COUNT = 160;
    private const int STAR_SEED = 4;
    private const float STAR_MIN_V = 0.38f;
    private const float MOON_U = 0.17f;
    private const float MOON_V = 0.8f;
    private const float MOON_RADIUS = 18f;
    private const float MOON_GLOW_RADIUS = 80f;
    private const float HORIZON_V = 0.18f;
    private const float MIDDLE_V = 0.55f;

    private static readonly Color TOP_COLOR = new Color(0.04f, 0.05f, 0.13f);
    private static readonly Color MIDDLE_COLOR = new Color(0.12f, 0.1f, 0.25f);
    private static readonly Color HORIZON_COLOR = new Color(0.36f, 0.2f, 0.38f);
    private static readonly Color BOTTOM_COLOR = new Color(0.24f, 0.15f, 0.28f);
    private static readonly Color MOON_COLOR = new Color(1f, 0.95f, 0.8f);

    private static Sprite _sprite;

    public static Color TopColor => TOP_COLOR;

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
        Color[] pixels = new Color[WIDTH * HEIGHT];
        Vector2 moon = new Vector2(MOON_U * WIDTH, MOON_V * HEIGHT);
        for (int y = 0; y < HEIGHT; y++)
        {
            Color sky = GetSkyColor((y + 0.5f) / HEIGHT);
            for (int x = 0; x < WIDTH; x++)
            {
                float distance = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), moon);
                float glow = Mathf.Clamp01(1f - distance / MOON_GLOW_RADIUS);
                Color color = Color.Lerp(sky, MOON_COLOR, glow * glow * 0.35f);
                float disc = Mathf.Clamp01(MOON_RADIUS + 0.5f - distance);
                pixels[y * WIDTH + x] = Color.Lerp(color, MOON_COLOR, disc);
            }
        }

        System.Random random = new System.Random(STAR_SEED);
        for (int i = 0; i < STAR_COUNT; i++)
        {
            int x = random.Next(WIDTH);
            int y = (int)Mathf.Lerp(STAR_MIN_V * HEIGHT, HEIGHT - 1, (float)random.NextDouble());
            float brightness = 0.35f + 0.65f * (float)random.NextDouble();
            AddStar(pixels, x, y, brightness, random.Next(4) == 0);
        }

        texture.SetPixels(pixels);
        texture.Apply();
        return Sprite.Create(texture, new Rect(0f, 0f, WIDTH, HEIGHT), new Vector2(0.5f, 0.5f), WIDTH);
    }

    private static Color GetSkyColor(float v)
    {
        if (v < HORIZON_V)
        {
            return Color.Lerp(BOTTOM_COLOR, HORIZON_COLOR, v / HORIZON_V);
        }

        if (v < MIDDLE_V)
        {
            return Color.Lerp(HORIZON_COLOR, MIDDLE_COLOR, (v - HORIZON_V) / (MIDDLE_V - HORIZON_V));
        }

        return Color.Lerp(MIDDLE_COLOR, TOP_COLOR, (v - MIDDLE_V) / (1f - MIDDLE_V));
    }

    private static void AddStar(Color[] pixels, int x, int y, float brightness, bool isLarge)
    {
        Blend(pixels, x, y, brightness);
        if (!isLarge)
        {
            return;
        }

        float side = brightness * 0.4f;
        Blend(pixels, x - 1, y, side);
        Blend(pixels, x + 1, y, side);
        Blend(pixels, x, y - 1, side);
        Blend(pixels, x, y + 1, side);
    }

    private static void Blend(Color[] pixels, int x, int y, float amount)
    {
        if (x < 0 || y < 0 || x >= WIDTH || y >= HEIGHT)
        {
            return;
        }

        int index = y * WIDTH + x;
        pixels[index] = Color.Lerp(pixels[index], Color.white, amount);
    }
}
