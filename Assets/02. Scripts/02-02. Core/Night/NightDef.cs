using System;
using System.Collections.Generic;

[Serializable]
public class NightDef
{
    public int Id;
    public List<int> Floors = new List<int>();
    public int Screws;
    public int SuspicionLimit;
    public int StarGoal;
    public int FloorGoal;
    public List<int> FortuneCandidates = new List<int>();
    public bool IsFloor4Locked;
    public List<GuestDef> Guests = new List<GuestDef>();
}
