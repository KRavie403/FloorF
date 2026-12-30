using TMPro;
using UnityEngine;

// Door hanger style tag next to an occupied room: gold circle for the loved digit, red for the feared one.
// Light sleepers get a navy tag. The tag hangs crooked with a red frame while its guest is scared.
public class RoomGuestTag : MonoBehaviour
{
    private const float TAG_WIDTH = 0.6f;
    private const float TAG_HEIGHT = 0.32f;
    private const float FRAME_EXTRA = 0.04f;
    private const float CIRCLE_SIZE = 0.26f;
    private const float CIRCLE_GAP = 0.15f;
    private const float DIGIT_SIZE = 2.5f;
    private const float SCARED_TILT = -14f;
    private const int DIGIT_SORTING_ORDER = 1;
    private const float FEAR_OUTLINE_WIDTH = 0.1f;
    private const float STRING_HEIGHT = 0.12f;
    private const string SKEPTIC_DIGIT = "4";
    private const string COLLECTOR_MARK = "==";

    private static readonly Color TAG_COLOR = new Color(0.96f, 0.91f, 0.78f);
    private static readonly Color SLEEPER_TAG_COLOR = new Color(0.16f, 0.2f, 0.36f);
    private static readonly Color SCARED_FRAME_COLOR = new Color(0.85f, 0.18f, 0.2f);
    private static readonly Color FRAME_COLOR = new Color(0.55f, 0.42f, 0.18f);
    private static readonly Color LOVE_COLOR = new Color(1f, 0.78f, 0.2f);
    private static readonly Color FEAR_COLOR = new Color(0.92f, 0.32f, 0.3f);
    private static readonly Color INK_COLOR = new Color(0.16f, 0.1f, 0.05f);
    private static readonly Color FEAR_INK_COLOR = Color.white;
    private static readonly Color32 FEAR_OUTLINE_COLOR = new Color32(90, 12, 10, 255);

    private Transform _love;
    private TextMeshPro _loveLabel;
    private Transform _fear;
    private TextMeshPro _fearLabel;
    private Renderer _frame;
    private Renderer _card;
    private bool _isScared;

    public void Init()
    {
        WorldFactory.CreateBlock(transform, "TagString", PrimitiveType.Quad, new Vector3(0f, TAG_HEIGHT / 2f + STRING_HEIGHT / 2f, 0.004f), new Vector3(0.015f, STRING_HEIGHT, 1f), FRAME_COLOR, false);
        _frame = WorldFactory.CreateBlock(transform, "TagFrame", PrimitiveType.Quad, new Vector3(0f, 0f, 0.003f), new Vector3(TAG_WIDTH + FRAME_EXTRA, TAG_HEIGHT + FRAME_EXTRA, 1f), FRAME_COLOR, false);
        _card = WorldFactory.CreateBlock(transform, "TagCard", PrimitiveType.Quad, new Vector3(0f, 0f, 0.002f), new Vector3(TAG_WIDTH, TAG_HEIGHT, 1f), TAG_COLOR, false);
        _love = CreateCircle("LoveCircle", LOVE_COLOR, out _loveLabel, INK_COLOR);
        _fear = CreateCircle("FearCircle", FEAR_COLOR, out _fearLabel, FEAR_INK_COLOR);
        _fearLabel.outlineWidth = FEAR_OUTLINE_WIDTH;
        _fearLabel.outlineColor = FEAR_OUTLINE_COLOR;
    }

    public void SetGuest(GuestDef guest)
    {
        gameObject.SetActive(guest != null);
        if (guest is null)
        {
            return;
        }

        switch (guest.GuestType)
        {
            case EGuestType.Collector:
                SetDigits(COLLECTOR_MARK, "");
                break;
            case EGuestType.Skeptic:
                SetDigits(SKEPTIC_DIGIT, "");
                break;
            default:
                SetDigits(guest.Lucky.ToString(), guest.Fear.ToString());
                break;
        }

        WorldFactory.SetColor(_card, guest.GuestType == EGuestType.Sleeper ? SLEEPER_TAG_COLOR : TAG_COLOR);
    }

    public void SetScared(bool isScared)
    {
        if (isScared == _isScared)
        {
            return;
        }

        _isScared = isScared;
        WorldFactory.SetColor(_frame, isScared ? SCARED_FRAME_COLOR : FRAME_COLOR);
        transform.localEulerAngles = new Vector3(0f, 0f, isScared ? SCARED_TILT : 0f);
    }

    private void SetDigits(string love, string fear)
    {
        bool hasFear = !string.IsNullOrEmpty(fear);
        _loveLabel.text = love;
        _fearLabel.text = fear;
        _fear.gameObject.SetActive(hasFear);
        _love.localPosition = new Vector3(hasFear ? -CIRCLE_GAP : 0f, 0f, 0f);
        _fear.localPosition = new Vector3(CIRCLE_GAP, 0f, 0f);
    }

    private Transform CreateCircle(string name, Color color, out TextMeshPro label, Color inkColor)
    {
        Transform root = new GameObject(name).transform;
        root.SetParent(transform, false);
        SpriteRenderer circle = new GameObject("Circle").AddComponent<SpriteRenderer>();
        circle.transform.SetParent(root, false);
        circle.transform.localScale = Vector3.one * CIRCLE_SIZE;
        circle.sprite = TempCircleSprite.Get();
        circle.color = color;
        label = WorldFactory.CreateText(root, "Digit", "", DIGIT_SIZE, new Vector3(0f, 0f, -0.002f), new Vector2(CIRCLE_SIZE, CIRCLE_SIZE));
        WorldFactory.SetDigitFont(label);
        label.fontStyle = FontStyles.Bold;
        label.color = inkColor;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.sortingOrder = DIGIT_SORTING_ORDER;
        return root;
    }
}
