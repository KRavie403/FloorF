using System;
using System.Collections.Generic;

[Serializable]
public class NightDef
{
    public int Id;
    public List<int> Floors = new List<int>();
    public int Screws;
    public int StarGoal;
    public int FloorGoal;
    public bool IsFloor4Locked;
    public float AwakeSeconds = 3.5f;
    public float PeekIntervalSeconds = 6f;
    public float PeekSeconds = 2f;
    public float PeekWarningSeconds = 1f;
    public float UnscrewSeconds = 1.2f;
    public int StrikeLimit = 3;
    public List<GuestDef> Guests = new List<GuestDef>();
}
