using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GuestModels
{
    // Believers and light sleepers cycle through these looks in arrival order. GuestPortraits uses the same order.
    public List<GuestLook> BelieverLooks = new List<GuestLook>();
    public GameObject Collector;
    public GameObject Skeptic;
    public RuntimeAnimatorController Controller;

    public GameObject Get(GuestDef guest, int guestIndex)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
            case EGuestType.Sleeper:
                return BelieverLooks.Count == 0 ? null : BelieverLooks[GetLookIndex(guestIndex, BelieverLooks.Count)].Model;
            case EGuestType.Collector:
                return Collector;
            default:
                return Skeptic;
        }
    }

    public Material GetMaterial(GuestDef guest, int guestIndex)
    {
        bool isBeliever = guest.GuestType == EGuestType.Believer || guest.GuestType == EGuestType.Sleeper;
        if (!isBeliever || BelieverLooks.Count == 0)
        {
            return null;
        }

        return BelieverLooks[GetLookIndex(guestIndex, BelieverLooks.Count)].Material;
    }

    public static int GetLookIndex(int guestIndex, int lookCount)
    {
        return guestIndex % lookCount;
    }
}
