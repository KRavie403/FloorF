using System.Collections.Generic;
using UnityEngine;

public class NightBackdrop : MonoBehaviour
{
    private const float SKY_DEPTH = 14f;
    private const float SKY_WIDTH = 36f;
    private const float GROUND_WIDTH = 70f;
    private const float GROUND_FRONT = -7f;
    private const float GROUND_BACK = 14f;
    private const float GROUND_THICKNESS = 0.2f;
    private const float GROUND_TOP = -0.06f;
    private const float SIDEWALK_FRONT = -2.8f;
    private const float SIDEWALK_BACK = 0.6f;
    private const float SIDEWALK_RAISE = 0.02f;
    private const float NIGHT_SKY_DIM = 0.6f;
    private const float FACING_YAW = 180f;
    private const float LAMP_GLOW_HEIGHT = 0.86f;
    private const float LAMP_GLOW_SIZE = 1.6f;
    private const float LAMP_LIGHT_RANGE = 6.5f;
    private const float LAMP_LIGHT_INTENSITY = 7f;
    private const float LAMP_LIGHT_FORWARD = 0.8f;
    private const float LAMP_GLOW_FORWARD = 0.25f;
    private const float BALUSTRADE_HEIGHT = 0.45f;
    private const float BALUSTRADE_Z = -2.6f;

    private static readonly Color GROUND_COLOR = new Color(0.025f, 0.025f, 0.035f);
    private static readonly Color SIDEWALK_COLOR = new Color(0.07f, 0.06f, 0.07f);
    private static readonly Color LEAF_COLOR = new Color(0.015f, 0.035f, 0.025f);
    private static readonly Color TRUNK_COLOR = new Color(0.035f, 0.025f, 0.02f);
    private static readonly Color NIGHT_TINT = new Color(0.5f, 0.52f, 0.62f);
    private static readonly Color LAMP_TINT = new Color(0.75f, 0.75f, 0.8f);
    private static readonly Color LAMP_GLOW_COLOR = new Color(1f, 0.8f, 0.4f, 0.7f);
    private static readonly Color LAMP_LIGHT_COLOR = new Color(1f, 0.82f, 0.55f);

    // x, z, height, extra yaw
    private static readonly List<Vector4> TREES = new List<Vector4>
    {
        new Vector4(-8.4f, 1.6f, 4.2f, 0f),
        new Vector4(-11.0f, 3.6f, 3.6f, 60f),
        new Vector4(7.4f, 1.6f, 4.4f, 20f),
        new Vector4(10.2f, 3.8f, 3.4f, -40f),
        new Vector4(-14.0f, 6.0f, 4.0f, 120f),
        new Vector4(13.4f, 6.0f, 4.2f, 90f),
    };

    private static readonly List<Vector4> CYPRESSES = new List<Vector4>
    {
        new Vector4(-6.3f, 0.7f, 3.0f, 0f),
        new Vector4(5.1f, 0.7f, 3.2f, 0f),
    };

    private static readonly List<Vector4> LAMPS = new List<Vector4>
    {
        new Vector4(-6.9f, -2.0f, 2.1f, 0f),
        new Vector4(5.7f, -2.0f, 2.1f, 0f),
    };

    private static readonly List<Vector4> URNS = new List<Vector4>
    {
        new Vector4(-6.0f, -2.6f, 0.7f, 0f),
        new Vector4(4.8f, -2.6f, 0.7f, 0f),
    };

    private static readonly List<Vector4> BENCHES = new List<Vector4>
    {
        new Vector4(-9.0f, -0.6f, 0.55f, 0f),
        new Vector4(8.4f, -0.6f, 0.55f, 0f),
    };

    private static readonly List<Vector2> BALUSTRADE_RUNS = new List<Vector2>
    {
        new Vector2(-15f, -6.6f),
        new Vector2(5.4f, 15f),
    };


    private static readonly List<Vector3> LEAF_OFFSETS = new List<Vector3>
    {
        Vector3.zero,
        new Vector3(-0.45f, -0.15f, 0f),
        new Vector3(0.45f, -0.1f, 0f),
        new Vector3(0.1f, 0.45f, 0f),
    };

    private SpriteRenderer _sky;

    public void Init(Camera mainCamera, float skyCenterY, BackdropModels models)
    {
        mainCamera.clearFlags = CameraClearFlags.SolidColor;
        mainCamera.backgroundColor = TempNightSkySprite.TopColor;

        GameObject sky = new GameObject("NightSky");
        sky.transform.SetParent(transform, false);
        sky.transform.localPosition = new Vector3(0f, skyCenterY, SKY_DEPTH);
        sky.transform.localScale = Vector3.one * SKY_WIDTH;
        _sky = sky.AddComponent<SpriteRenderer>();
        _sky.sprite = TempNightSkySprite.Get();

        InitGround();
        InitTrees(models);
        PlaceAll(models.Cypress, "Cypress", CYPRESSES);
        PlaceAll(models.StoneUrn, "StoneUrn", URNS);
        PlaceAll(models.Bench, "Bench", BENCHES);
        InitLamps(models.StreetLamp);
        InitBalustrades(models.Balustrade);
    }

    public void SetNightMode(bool isNight)
    {
        float dim = isNight ? NIGHT_SKY_DIM : 1f;
        _sky.color = new Color(dim, dim, dim, 1f);
    }

    private void InitGround()
    {
        float groundDepth = GROUND_BACK - GROUND_FRONT;
        Renderer ground = WorldFactory.CreateBlock(transform, "Ground", PrimitiveType.Cube, new Vector3(0f, GROUND_TOP - GROUND_THICKNESS / 2f, GROUND_FRONT + groundDepth / 2f), new Vector3(GROUND_WIDTH, GROUND_THICKNESS, groundDepth), GROUND_COLOR, false);
        float sidewalkDepth = SIDEWALK_BACK - SIDEWALK_FRONT;
        Renderer sidewalk = WorldFactory.CreateBlock(transform, "Sidewalk", PrimitiveType.Cube, new Vector3(0f, GROUND_TOP - GROUND_THICKNESS / 2f + SIDEWALK_RAISE, SIDEWALK_FRONT + sidewalkDepth / 2f), new Vector3(GROUND_WIDTH, GROUND_THICKNESS, sidewalkDepth), SIDEWALK_COLOR, false);
        WorldFactory.SetMatte(ground);
        WorldFactory.SetMatte(sidewalk);
    }

    private void InitTrees(BackdropModels models)
    {
        if (models.Tree != null)
        {
            PlaceAll(models.Tree, "Tree", TREES);
            return;
        }

        for (int i = 0; i < TREES.Count; i++)
        {
            CreateTempTree(i, TREES[i]);
        }
    }

    private void InitLamps(GameObject lampModel)
    {
        if (lampModel == null)
        {
            return;
        }

        PlaceAll(lampModel, "StreetLamp", LAMPS, LAMP_TINT);
        for (int i = 0; i < LAMPS.Count; i++)
        {
            Vector4 lamp = LAMPS[i];
            GameObject glow = new GameObject($"StreetLampGlow{i + 1}");
            glow.transform.SetParent(transform, false);
            glow.transform.localPosition = new Vector3(lamp.x, GROUND_TOP + lamp.z * LAMP_GLOW_HEIGHT, lamp.y - LAMP_GLOW_FORWARD);
            glow.transform.localScale = Vector3.one * LAMP_GLOW_SIZE;
            SpriteRenderer renderer = glow.AddComponent<SpriteRenderer>();
            renderer.sprite = TempGlowSprite.Get();
            renderer.color = LAMP_GLOW_COLOR;

            GameObject lightObject = new GameObject($"StreetLampLight{i + 1}");
            lightObject.transform.SetParent(transform, false);
            lightObject.transform.localPosition = new Vector3(lamp.x, GROUND_TOP + lamp.z * LAMP_GLOW_HEIGHT, lamp.y - LAMP_LIGHT_FORWARD);
            Light lampLight = lightObject.AddComponent<Light>();
            lampLight.type = LightType.Point;
            lampLight.range = LAMP_LIGHT_RANGE;
            lampLight.intensity = LAMP_LIGHT_INTENSITY;
            lampLight.color = LAMP_LIGHT_COLOR;
            lampLight.shadows = LightShadows.None;
        }
    }

    private void InitBalustrades(GameObject model)
    {
        if (model == null)
        {
            return;
        }

        Transform sample = WorldFactory.CreateModel(transform, "BalustradeSample", model, Vector3.zero, BALUSTRADE_HEIGHT, FACING_YAW);
        float width = GetWidth(sample.gameObject);
        Destroy(sample.gameObject);
        int index = 0;
        foreach (Vector2 run in BALUSTRADE_RUNS)
        {
            for (float x = run.x + width / 2f; x + width / 2f <= run.y; x += width)
            {
                index++;
                Transform balustrade = WorldFactory.CreateModel(transform, $"Balustrade{index}", model, new Vector3(x, GROUND_TOP + SIDEWALK_RAISE, BALUSTRADE_Z), BALUSTRADE_HEIGHT, FACING_YAW);
                SetTint(balustrade, NIGHT_TINT);
            }
        }
    }

    private void PlaceAll(GameObject model, string label, List<Vector4> spots)
    {
        PlaceAll(model, label, spots, NIGHT_TINT);
    }

    private void PlaceAll(GameObject model, string label, List<Vector4> spots, Color tint)
    {
        if (model == null)
        {
            return;
        }

        for (int i = 0; i < spots.Count; i++)
        {
            Vector4 spot = spots[i];
            Transform placed = WorldFactory.CreateModel(transform, $"{label}{i + 1}", model, new Vector3(spot.x, GROUND_TOP, spot.y), spot.z, FACING_YAW + spot.w);
            SetTint(placed, tint);
        }
    }

    private static void SetTint(Transform target, Color tint)
    {
        foreach (Renderer renderer in target.GetComponentsInChildren<Renderer>())
        {
            WorldFactory.SetColor(renderer, tint);
        }
    }

    private static float GetWidth(GameObject target)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();
        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds.size.x;
    }

    private void CreateTempTree(int index, Vector4 tree)
    {
        float trunkHeight = tree.z * 0.3f;
        float leafSize = tree.z * 0.4f;
        Renderer trunk = WorldFactory.CreateBlock(transform, $"TreeTrunk{index + 1}", PrimitiveType.Cylinder, new Vector3(tree.x, trunkHeight / 2f, tree.y), new Vector3(0.18f, trunkHeight / 2f, 0.18f), TRUNK_COLOR, false);
        WorldFactory.SetMatte(trunk);
        for (int i = 0; i < LEAF_OFFSETS.Count; i++)
        {
            Vector3 offset = LEAF_OFFSETS[i] * leafSize;
            float size = leafSize * (i == 0 ? 1.1f : 0.8f);
            Renderer leaves = WorldFactory.CreateBlock(transform, $"TreeLeaves{index + 1}_{i + 1}", PrimitiveType.Sphere, new Vector3(tree.x, trunkHeight + leafSize * 0.35f, tree.y) + offset, Vector3.one * size, LEAF_COLOR, false);
            WorldFactory.SetMatte(leaves);
        }
    }
}
