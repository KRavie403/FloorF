public static class GuestLabels
{
    public static string GetBadge(GuestDef guest)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
                return $"{guest.Lucky}!";
            case EGuestType.Sleeper:
                return $"{guest.Lucky}z";
            case EGuestType.Collector:
                return "==";
            default:
                return "4?";
        }
    }

    public static string GetCardText(GuestDef guest)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
                return Localization.Format("guest.believer", guest.Lucky, guest.Fear);
            case EGuestType.Sleeper:
                return Localization.Format("guest.sleeper", guest.Lucky, guest.Fear);
            case EGuestType.Collector:
                return Localization.Get("guest.collector");
            default:
                return Localization.Get("guest.skeptic");
        }
    }
}
