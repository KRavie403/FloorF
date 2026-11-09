using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class GuestModels
{
    public List<GameObject> Believers = new List<GameObject>();
    public GameObject Collector;
    public GameObject Skeptic;
    public RuntimeAnimatorController Controller;

    public GameObject Get(GuestDef guest, int guestIndex)
    {
        switch (guest.GuestType)
        {
            case EGuestType.Believer:
            case EGuestType.Sleeper:
                return Believers.Count == 0 ? null : Believers[guestIndex % Believers.Count];
            case EGuestType.Collector:
                return Collector;
            default:
                return Skeptic;
        }
    }
}
