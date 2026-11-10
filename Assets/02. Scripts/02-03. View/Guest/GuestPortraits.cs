using UnityEngine;

public class GuestPortraits
{
    private readonly Sprite _believer;
    private readonly Sprite _collector;
    private readonly Sprite _skeptic;

    public GuestPortraits(Sprite believer, Sprite collector, Sprite skeptic)
    {
        _believer = believer;
        _collector = collector;
        _skeptic = skeptic;
    }

    public Sprite Get(EGuestType type)
    {
        switch (type)
        {
            case EGuestType.Believer:
            case EGuestType.Sleeper:
                return _believer;
            case EGuestType.Collector:
                return _collector;
            default:
                return _skeptic;
        }
    }
}
