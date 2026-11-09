using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;
using UnityEngine;

public class EndingDesk : MonoBehaviour
{
    private const float PAPER_WIDTH = 0.8f;
    private const float PAPER_ASPECT = 977f / 939f;
    private const float PAPER_YAW = -12f;
    private const float HEADLINE_TILT = 7f;
    private const float HEADLINE_CENTER_Y = 0.67f;
    private const float HEADLINE_WIDTH = 0.74f;
    private const float HEADLINE_HEIGHT = 0.22f;
    private const float CAMERA_FOV = 32f;
    private const int CAMERA_DEPTH = 5;
    private const float DOLLY_SECONDS = 3.5f;
    private const float HOLD_SECONDS = 2.5f;
    private const float DESK_HEIGHT = 0.5f;
    private const float DESK_BACK_SHIFT = 0.3f;
    private const float SPOT_INTENSITY = 6f;
    private const float SPOT_RANGE = 4f;
    private const float SPOT_ANGLE = 48f;
    private const float SPOT_INNER_ANGLE = 30f;
    private const float DIM_LIGHT = 0.12f;
    private const float DIM_AMBIENT = 0.15f;

    private static readonly Vector3 RIG_POSITION = new Vector3(200f, -200f, 0f);
    private static readonly Vector3 WIDE_OFFSET = new Vector3(0f, 1.1f, -1.4f);
    private static readonly Vector3 CLOSE_OFFSET = new Vector3(0f, 0.62f, -0.28f);
    private static readonly Color BACKGROUND_COLOR = new Color(0.08f, 0.05f, 0.04f);
    private static readonly Color INK_COLOR = new Color(0.29f, 0.25f, 0.2f);
    private static readonly Color SPOT_COLOR = new Color(1f, 0.88f, 0.68f);
    private static readonly Vector3 SPOT_OFFSET = new Vector3(0f, 1.5f, -0.35f);

    private readonly List<Light> _sunLights = new List<Light>();
    private readonly List<float> _sunIntensities = new List<float>();
    private Camera _camera;
    private Light _spot;
    private float _ambientIntensity = 1f;
    private bool _isDimmed;
    private Transform _headline;
    private TextMeshPro _headlineText;
    private Tween _dollyTween;

    private void OnDisable()
    {
        _dollyTween?.Kill();
        SetDimmed(false);
    }

    public void Init(DeskModels models, Sprite newspaperSprite, TMP_FontAsset headlineFont)
    {
        transform.position = RIG_POSITION;
        if (models.Desk != null)
        {
            Transform desk = WorldFactory.CreateModel(transform, "Desk", models.Desk, new Vector3(0f, -DESK_HEIGHT, 0f), DESK_HEIGHT, 0f);
            desk.position += new Vector3(0f, 0f, DESK_BACK_SHIFT);
        }

        Place(models.Bell, "Bell", new Vector3(-0.85f, 0f, 0.35f), 0.2f, 20f);
        Place(models.Pouch, "LuckyPouch", new Vector3(0.82f, 0f, 0.32f), 0.32f, -15f);
        Place(models.Key, "Key", new Vector3(0.62f, 0f, -0.35f), 0.03f, 35f);
        InitNewspaper(newspaperSprite, headlineFont);
        InitCamera();
        InitSpotlight();
    }

    public async UniTask PlayAsync(CancellationToken token)
    {
        _headlineText.text = StoryLines.EndingHeadline;
        Vector3 center = transform.position;
        Vector3 headline = _headline.position;
        _camera.enabled = true;
        SetDimmed(true);
        _dollyTween?.Kill();
        float progress = 0f;
        SetCamera(center, headline, 0f);
        _dollyTween = DOTween.To(() => progress, value =>
        {
            progress = value;
            SetCamera(center, headline, value);
        }, 1f, DOLLY_SECONDS).SetEase(Ease.InOutSine);
        await UniTask.Delay(TimeSpan.FromSeconds(DOLLY_SECONDS + HOLD_SECONDS), cancellationToken: token);
    }

    public void Hide()
    {
        _dollyTween?.Kill();
        _camera.enabled = false;
        SetDimmed(false);
    }

    private void InitSpotlight()
    {
        GameObject spotObject = new GameObject("DeskSpotlight");
        spotObject.transform.SetParent(transform, false);
        spotObject.transform.localPosition = SPOT_OFFSET;
        spotObject.transform.LookAt(transform.position);
        _spot = spotObject.AddComponent<Light>();
        _spot.type = LightType.Spot;
        _spot.color = SPOT_COLOR;
        _spot.intensity = SPOT_INTENSITY;
        _spot.range = SPOT_RANGE;
        _spot.spotAngle = SPOT_ANGLE;
        _spot.innerSpotAngle = SPOT_INNER_ANGLE;
        _spot.shadows = LightShadows.None;
        _spot.enabled = false;
    }

    // The desk scene is lit only by its spotlight, so the hotel lights are dimmed while it plays.
    private void SetDimmed(bool isDimmed)
    {
        if (_isDimmed == isDimmed)
        {
            return;
        }

        _isDimmed = isDimmed;
        _spot.enabled = isDimmed;
        if (isDimmed)
        {
            _sunLights.Clear();
            _sunIntensities.Clear();
            foreach (Light light in FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional && light.enabled)
                {
                    _sunLights.Add(light);
                    _sunIntensities.Add(light.intensity);
                    light.intensity *= DIM_LIGHT;
                }
            }

            _ambientIntensity = RenderSettings.ambientIntensity;
            RenderSettings.ambientIntensity = DIM_AMBIENT;
            return;
        }

        for (int i = 0; i < _sunLights.Count; i++)
        {
            if (_sunLights[i] != null)
            {
                _sunLights[i].intensity = _sunIntensities[i];
            }
        }

        RenderSettings.ambientIntensity = _ambientIntensity;
    }

    private void InitNewspaper(Sprite newspaperSprite, TMP_FontAsset headlineFont)
    {
        Transform paper = new GameObject("Newspaper").transform;
        paper.SetParent(transform, false);
        paper.localPosition = new Vector3(0f, 0.003f, 0f);
        paper.localRotation = Quaternion.Euler(90f, PAPER_YAW, 0f);

        if (newspaperSprite != null)
        {
            GameObject image = new GameObject("NewspaperImage");
            image.transform.SetParent(paper, false);
            SpriteRenderer renderer = image.AddComponent<SpriteRenderer>();
            renderer.sprite = newspaperSprite;
            image.transform.localScale = Vector3.one * (PAPER_WIDTH / newspaperSprite.bounds.size.x);
        }

        float paperHeight = PAPER_WIDTH * PAPER_ASPECT;
        Vector3 headlinePosition = new Vector3(0f, (HEADLINE_CENTER_Y - 0.5f) * paperHeight, -0.002f);
        TextMeshPro text = WorldFactory.CreateText(paper, "Headline", "", 1f, headlinePosition, new Vector2(PAPER_WIDTH * HEADLINE_WIDTH, paperHeight * HEADLINE_HEIGHT));
        text.enableAutoSizing = true;
        text.fontSizeMin = 0.05f;
        text.fontSizeMax = 0.47f;
        text.color = INK_COLOR;
        text.sortingOrder = 1;
        if (headlineFont != null)
        {
            text.font = headlineFont;
        }
        text.transform.localRotation = Quaternion.Euler(0f, 0f, HEADLINE_TILT);
        _headline = text.transform;
        _headlineText = text;
    }

    private void InitCamera()
    {
        GameObject cameraObject = new GameObject("DeskCamera");
        cameraObject.transform.SetParent(transform, false);
        _camera = cameraObject.AddComponent<Camera>();
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = BACKGROUND_COLOR;
        _camera.fieldOfView = CAMERA_FOV;
        _camera.nearClipPlane = 0.02f;
        _camera.farClipPlane = 20f;
        _camera.depth = CAMERA_DEPTH;
        _camera.enabled = false;
    }

    private void SetCamera(Vector3 center, Vector3 headline, float progress)
    {
        Vector3 wide = center + WIDE_OFFSET;
        Vector3 close = headline + CLOSE_OFFSET;
        Transform cameraTransform = _camera.transform;
        cameraTransform.position = Vector3.Lerp(wide, close, progress);
        cameraTransform.LookAt(Vector3.Lerp(center, headline, progress));
    }

    private void Place(GameObject model, string name, Vector3 bottomCenter, float height, float yaw)
    {
        if (model == null)
        {
            return;
        }

        WorldFactory.CreateModel(transform, name, model, bottomCenter, height, yaw);
    }
}
