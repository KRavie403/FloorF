public static class GuestLabels
{
    public static string GetBadge(GuestDef guest)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
                return $"{guest.Lucky}!";
            case EGuestType.Collector:
                return "==";
            case EGuestType.Numerologist:
                return $"={guest.TargetSum}";
            case EGuestType.Auditor:
                return "Audit";
            default:
                return "4?";
        }
    }

    public static string GetCardText(GuestDef guest)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
                return $"<b>Loves {guest.Lucky}</b>\nFears {guest.Fear}";
            case EGuestType.Collector:
                return "<b>Collector</b>\nLikes repeated digits";
            case EGuestType.Numerologist:
                return $"<b>Numerologist</b>\nSum = {guest.TargetSum}";
            case EGuestType.Auditor:
                return "<b>Auditor</b>\nAlways 1 star. 2x suspicion on her floor";
            default:
                return "<b>Skeptic</b>\nExtra star if the plate has a 4";
        }
    }
}
