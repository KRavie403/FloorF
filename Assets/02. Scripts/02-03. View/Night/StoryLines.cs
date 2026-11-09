public static class StoryLines
{
    public const string NOTE_SIGNATURE = "With love, Nana";
    public const string NOTE_LINES =
        "<indent=88>Please look after my hotel</indent>\n" +
        "for one week. Just seven nights.\n" +
        "In parts of Asia, 4 sounds like\n" +
        "the word for death. So this building\n" +
        "has no fourth floor. Only F.\n" +
        "<indent=250>" + NOTE_SIGNATURE + "</indent>";
    public const string GUIDE_TITLE = "A few hotel secrets";
    public const string GUIDE_BODY =
        "Love and fear live in numbers.\n" +
        "A plate is only a plate.\n" +
        "Numbers climb the hall.\n" +
        "Mind the lit rooms.\n" +
        "Be kind to F.";
    public const string HINT_DRAG = "Guests don't read rooms. They read numbers.";
    public const string HINT_DRAG_DETAIL = "Drag the guest card onto a room.";
    public const string HINT_DARK = "Guests sleep with one eye open. Work in the dark.";
    public const string HINT_DARK_DETAIL = "Lit rooms are awake. Change plates only when the light is out.";
    public const string HINT_PLATE = "Same room. New number.";
    public const string HINT_PLATE_DETAIL = "Click a digit on an empty room's plate to change it.";
    public const string HINT_CLOSE = "Everyone is in. Close for the night when the stars look right.";
    public const string ENDING_HEADLINE = "<b>Floor 4 opens at last</b>\n<size=42%>The hotel that hid a number now has a fourth floor.</size>";
    public const string REOPEN_HEADLINE = "Hotel closed after complaints. Reopens tonight.";

    private const int RUMOR_BELIEF = 3;
    private const int SPREAD_BELIEF = 6;
    private const int NEW_LUCKY_BELIEF = 9;

    public static string GetNightStartLine(int nightId)
    {
        switch (nightId)
        {
            case 4:
                return "We are out of rooms. Grandma's key opens F. If one guest sleeps well up there, people will start talking.";
            case 5:
                return "Word got around. Tonight they peek more often.";
            case 6:
                return "Someone asked for F. By name.";
            case 7:
                return "Tonight we take the F down.";
            default:
                return "";
        }
    }

    public static string GetHeadline(int belief, bool isReopening)
    {
        if (isReopening)
        {
            return REOPEN_HEADLINE;
        }

        if (belief >= NEW_LUCKY_BELIEF)
        {
            return "Four. The new lucky number?";
        }

        if (belief >= SPREAD_BELIEF)
        {
            return "Lucky F? Rumors spread.";
        }

        if (belief >= RUMOR_BELIEF)
        {
            return "Guest sleeps well on F. Coincidence?";
        }

        return "Nobody sleeps on F.";
    }
}
