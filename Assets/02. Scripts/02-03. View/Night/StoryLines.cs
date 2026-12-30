public static class StoryLines
{
    private const int FIRST_LINE_NIGHT = 2;
    private const int LAST_LINE_NIGHT = 7;
    private const int RUMOR_BELIEF = 3;
    private const int SPREAD_BELIEF = 6;
    private const int NEW_LUCKY_BELIEF = 9;
    private const string NIGHT_START_KEY = "night.start.";

    public static string NoteLines => Localization.Get("story.note");
    public static string EndingNoteLines => Localization.Get("story.ending_note");
    public static string GuideTitle => Localization.Get("story.guide_title");
    public static string GuideBody => Localization.Get("story.guide_body");
    public static string HintDrag => Localization.Get("hint.drag");
    public static string HintDragDetail => Localization.Get("hint.drag_detail");
    public static string HintDark => Localization.Get("hint.dark");
    public static string HintDarkDetail => Localization.Get("hint.dark_detail");
    public static string HintPlate => Localization.Get("hint.plate");
    public static string HintPlateDetail => Localization.Get("hint.plate_detail");
    public static string HintClose => Localization.Get("hint.close");
    public static string HintCloseDetail => Localization.Get("hint.close_detail");
    public static string HintScared => Localization.Get("hint.scared");
    public static string HintScaredDetail => Localization.Get("hint.scared_detail");
    public static string EndingHeadline => Localization.Get("headline.ending");

    public static string GetNightStartLine(int nightId)
    {
        if (nightId < FIRST_LINE_NIGHT || nightId > LAST_LINE_NIGHT)
        {
            return "";
        }

        return Localization.Get(NIGHT_START_KEY + nightId);
    }

    public static string GetHeadline(int belief, bool isReopening)
    {
        if (isReopening)
        {
            return Localization.Get("headline.reopen");
        }

        if (belief >= NEW_LUCKY_BELIEF)
        {
            return Localization.Get("headline.new_lucky");
        }

        if (belief >= SPREAD_BELIEF)
        {
            return Localization.Get("headline.spread");
        }

        if (belief >= RUMOR_BELIEF)
        {
            return Localization.Get("headline.rumor");
        }

        return Localization.Get("headline.nobody");
    }
}
