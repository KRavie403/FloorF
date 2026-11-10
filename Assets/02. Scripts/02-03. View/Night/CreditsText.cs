public static class CreditsText
{
    private const string BODY_FORMAT =
        "\n\n\n<size=220%><b>Floor F</b></size>\n\n" +
        "<size=130%>{0}</size>\n\n\n" +
        "{1}";

    public static string GetBody()
    {
        return string.Format(BODY_FORMAT, Localization.Get("credits.made_by"), Localization.Get("credits.thanks"));
    }
}
