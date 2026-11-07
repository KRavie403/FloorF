using System;

[Serializable]
public class GuestDef
{
    public string Type;
    public int Lucky;
    public int Fear;
    public int TargetSum;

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
                case "numerologist":
                    return EGuestType.Numerologist;
                case "auditor":
                    return EGuestType.Auditor;
                case "skeptic":
                    return EGuestType.Skeptic;
                default:
                    throw new InvalidOperationException($"Unknown guest type: {Type}");
            }
        }
    }
}
