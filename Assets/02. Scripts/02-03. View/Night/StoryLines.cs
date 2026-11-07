public static class StoryLines
{
    public const string NOTE_REQUEST = "Please look after my hotel for one week. Just seven nights.";
    public const string NOTE_BACKGROUND = "In parts of Asia, 4 sounds like the word for death. So this building has no fourth floor. Only F.";
    public const string NOTE_SIGNATURE = "With love, Nana";
    public const string HINT_DRAG = "Guests don't read rooms. They read numbers.";
    public const string HINT_DRAG_DETAIL = "Drag the guest card onto a room.";
    public const string HINT_DARK = "Guests sleep with one eye open. Work in the dark.";
    public const string HINT_DARK_DETAIL = "Lit rooms are awake. Change plates only when the light is out.";
    public const string HINT_PLATE = "Same room. New number.";
    public const string HINT_PLATE_DETAIL = "Click a digit on an empty room's plate to change it.";
    public const string HINT_CLOSE = "Everyone is in. Close for the night when the stars look right.";
    public const string REOPEN_HEADLINE = "Hotel closed after complaints. Reopens tonight.";

    private const int RUMOR_BELIEF = 3;
    private const int SPREAD_BELIEF = 6;
    private const int NEW_LUCKY_BELIEF = 9;

    public static string GetNightStartLine(int nightId)
    {
        switch (nightId)
        {
            case 4:
                return "We are out of rooms. Grandma's key opens F.";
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
