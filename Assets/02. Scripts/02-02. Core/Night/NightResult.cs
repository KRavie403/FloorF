using System.Collections.Generic;

public class NightResult
{
    public NightResult(List<GuestStay> stays, int stars, int floorLuckyCount, int suspicion, bool isSuccess)
    {
        Stays = stays;
        Stars = stars;
        FloorLuckyCount = floorLuckyCount;
        Suspicion = suspicion;
        IsSuccess = isSuccess;
    }

    public IReadOnlyList<GuestStay> Stays { get; }
    public int Stars { get; }
    public int FloorLuckyCount { get; }
    public int Suspicion { get; }
    public bool IsSuccess { get; }
}
