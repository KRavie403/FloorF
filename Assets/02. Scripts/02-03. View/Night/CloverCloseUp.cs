using DG.Tweening;
using UnityEngine;

public class CloverCloseUp : MonoBehaviour
{
    private const int TEXTURE_SIZE = 1024;
    private const int DEPTH_BITS = 16;
    private const float MODEL_HEIGHT = 1f;
    private const float MODEL_YAW = 180f;
    private const float CAMERA_FOV = 20f;
    private const float FOCUS_HEIGHT = 0.86f;
    private const float FOCUS_SIDE = 0.06f;
    private const float CLOSE_DISTANCE = 0.5f;
    private const float FULL_DISTANCE = 3.4f;
    private const float FULL_FOCUS_HEIGHT = 0.5f;
    private const float DRIFT_ANGLE = 6f;
    private const float DRIFT_SECONDS = 2f;
    private const float CAMERA_PITCH = -10f;
    private const float RISING_FOCUS_HEIGHT = 0.12f;
    private const float RISING_FULL_FOCUS_HEIGHT = 0.74f;
    private const float RISING_FULL_DISTANCE = 4f;

    private static readonly Vector3 RIG_POSITION = new Vector3(0f, -100f, 0f);
    private static readonly Color MODEL_BOOST = new Color(1.5f, 1.5f, 1.4f, 1f);

    private Camera _camera;
    private RenderTexture _texture;
    private Vector3 _closeFocus;
    private Vector3 _fullFocus;
    private float _fullDistance = FULL_DISTANCE;
    private Tween _driftTween;
    private float _zoom;
    private float _drift;

    public RenderTexture Texture => _texture;

    private void OnDisable()
    {
        _driftTween?.Kill();
    }

    private void OnDestroy()
    {
        if (_texture != null)
        {
            _texture.Release();
            Destroy(_texture);
        }
    }

    public void Init(GameObject cloverModel, Color background)
    {
        transform.position = RIG_POSITION;
        if (cloverModel != null)
        {
            Transform model = WorldFactory.CreateModel(transform, "CloverModel", cloverModel, Vector3.zero, MODEL_HEIGHT, MODEL_YAW);
            foreach (Renderer renderer in model.GetComponentsInChildren<Renderer>())
            {
                WorldFactory.SetColor(renderer, MODEL_BOOST);
            }
        }

        _closeFocus = transform.position + new Vector3(FOCUS_SIDE, FOCUS_HEIGHT * MODEL_HEIGHT, 0f);
        _fullFocus = transform.position + new Vector3(0f, FULL_FOCUS_HEIGHT * MODEL_HEIGHT, 0f);

        _texture = new RenderTexture(TEXTURE_SIZE, TEXTURE_SIZE, DEPTH_BITS);
        GameObject cameraObject = new GameObject("CloverCamera");
        cameraObject.transform.SetParent(transform, false);
        _camera = cameraObject.AddComponent<Camera>();
        _camera.clearFlags = CameraClearFlags.SolidColor;
        _camera.backgroundColor = background;
        _camera.fieldOfView = CAMERA_FOV;
        _camera.nearClipPlane = 0.01f;
        _camera.farClipPlane = 20f;
        _camera.targetTexture = _texture;
        _camera.enabled = false;
        SetZoom(0f);
    }

    public void SetVisible(bool isVisible)
    {
        _camera.enabled = isVisible;
        _driftTween?.Kill();
        if (!isVisible)
        {
            return;
        }

        _drift = -1f;
        _driftTween = DOTween.To(() => _drift, value =>
        {
            _drift = value;
            RefreshCamera();
        }, 1f, DRIFT_SECONDS).SetEase(Ease.Linear);
    }

    public void SetRisingShot(bool isRising)
    {
        float height = isRising ? RISING_FOCUS_HEIGHT : FOCUS_HEIGHT;
        _closeFocus = transform.position + new Vector3(isRising ? 0f : FOCUS_SIDE, height * MODEL_HEIGHT, 0f);
        float fullHeight = isRising ? RISING_FULL_FOCUS_HEIGHT : FULL_FOCUS_HEIGHT;
        _fullFocus = transform.position + new Vector3(0f, fullHeight * MODEL_HEIGHT, 0f);
        _fullDistance = isRising ? RISING_FULL_DISTANCE : FULL_DISTANCE;
        RefreshCamera();
    }

    public void SetZoom(float zoom)
    {
        _zoom = Mathf.Clamp01(zoom);
        RefreshCamera();
    }

    private void RefreshCamera()
    {
        Vector3 focus = Vector3.Lerp(_closeFocus, _fullFocus, _zoom);
        float distance = Mathf.Lerp(CLOSE_DISTANCE, _fullDistance, _zoom);
        Quaternion orbit = Quaternion.Euler(CAMERA_PITCH, _drift * DRIFT_ANGLE, 0f);
        Transform cameraTransform = _camera.transform;
        cameraTransform.position = focus + orbit * new Vector3(0f, 0f, -distance);
        cameraTransform.LookAt(focus);
    }
}
