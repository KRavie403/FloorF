public static class GuestLabels
{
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
