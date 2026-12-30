using System.Collections.Generic;
using UnityEngine;

public class GuestPortraits
{
    private readonly List<Sprite> _believers;
    private readonly Sprite _collector;
    private readonly Sprite _skeptic;

    public GuestPortraits(List<Sprite> believers, Sprite collector, Sprite skeptic)
    {
        _believers = believers;
        _collector = collector;
        _skeptic = skeptic;
    }

    // Matches GuestModels: the same guest index picks the same believer look.
    public Sprite Get(GuestDef guest, int guestIndex)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
            case EGuestType.Sleeper:
                return _believers.Count == 0 ? null : _believers[GuestModels.GetLookIndex(guestIndex, _believers.Count)];
            case EGuestType.Collector:
                return _collector;
            default:
                return _skeptic;
        }
    }
}
