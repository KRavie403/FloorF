using System;

[Serializable]
public class GuestDef
{
    public string Type;
    public int Lucky;
    public int Fear;

    public EGuestType GuestType
    {
        get
        {
            switch (Type)
            {
                case "believer":
                    return EGuestType.Believer;
                case "collector":
                    return EGuestType.Collector;
                case "skeptic":
                    return EGuestType.Skeptic;
                case "sleeper":
                    return EGuestType.Sleeper;
                default:
                    throw new InvalidOperationException($"Unknown guest type: {Type}");
            }
        }
    }
}
