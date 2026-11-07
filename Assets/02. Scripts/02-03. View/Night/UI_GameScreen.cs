using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UI_GameScreen : MonoBehaviour
{
    private const float REFERENCE_WIDTH = 1280f;
    private const float REFERENCE_HEIGHT = 720f;
    private const float QUEUE_HEIGHT = 116f;
    private const float QUEUE_SIDE_MARGIN = 170f;

    [Header("Hierarchy")]
    [SerializeField]
    private HotelView _hotelView;

    private void Awake()
    {
        InitEventSystem();
        RectTransform canvas = InitCanvas();

        RectTransform queueArea = UIFactory.CreateRect(canvas, "GuestQueue");
        queueArea.anchorMin = new Vector2(0f, 0f);
        queueArea.anchorMax = new Vector2(1f, 0f);
        queueArea.pivot = new Vector2(0.5f, 0f);
        queueArea.offsetMin = new Vector2(QUEUE_SIDE_MARGIN, 8f);
        queueArea.offsetMax = new Vector2(-QUEUE_SIDE_MARGIN, 8f + QUEUE_HEIGHT);
        Image queueBackground = queueArea.gameObject.AddComponent<Image>();
        queueBackground.color = new Color(0.08f, 0.09f, 0.12f, 0.6f);
        queueArea.gameObject.AddComponent<UI_GuestQueue>().Init();

        UI_Hud hud = UIFactory.CreateRect(canvas, "Hud").gameObject.AddComponent<UI_Hud>();
        UIFactory.Stretch((RectTransform)hud.transform);
        hud.Init();

        RectTransform ghost = InitDragGhost(canvas);
        DragController drag = gameObject.AddComponent<DragController>();
        drag.Init(_hotelView, queueArea, ghost);

        UI_DigitPicker picker = UIFactory.CreateRect(canvas, "DigitPicker").gameObject.AddComponent<UI_DigitPicker>();
        UIFactory.Stretch((RectTransform)picker.transform);
        picker.Init();

        UI_NightResult result = UIFactory.CreateRect(canvas, "NightResult").gameObject.AddComponent<UI_NightResult>();
        UIFactory.Stretch((RectTransform)result.transform);
        result.Init();
    }

    private void InitEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem", typeof(EventSystem));
            InputSystemUIInputModule module = eventSystem.AddComponent<InputSystemUIInputModule>();
            module.AssignDefaultActions();
        }

        Camera mainCamera = _hotelView.MainCamera;
        if (mainCamera.GetComponent<PhysicsRaycaster>() == null)
        {
            mainCamera.gameObject.AddComponent<PhysicsRaycaster>();
        }
    }

    private RectTransform InitCanvas()
    {
        GameObject canvasObject = new GameObject("GameCanvas", typeof(RectTransform));
        canvasObject.transform.SetParent(transform, false);
        Canvas canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(REFERENCE_WIDTH, REFERENCE_HEIGHT);
        scaler.matchWidthOrHeight = 0.5f;
        canvasObject.AddComponent<GraphicRaycaster>();
        return (RectTransform)canvasObject.transform;
    }

    private static RectTransform InitDragGhost(RectTransform canvas)
    {
        Image ghost = UIFactory.CreatePanel(canvas, "DragGhost", new Color(0.22f, 0.36f, 0.62f, 0.85f));
        ghost.raycastTarget = false;
        RectTransform rect = ghost.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = new Vector2(-0.9f, 0.5f);
        rect.sizeDelta = new Vector2(108f, 60f);
        UIFactory.CreateText(rect, "DragGhostText", "", 16f, TextAlignmentOptions.Center);
        return rect;
    }
}
