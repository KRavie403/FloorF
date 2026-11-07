using System.Collections.Generic;

public class NightResult
{
    public NightResult(List<GuestStay> stays, int stars, int floorLuckyCount, bool isCaught, bool isSuccess)
    {
        Stays = stays;
        Stars = stars;
        FloorLuckyCount = floorLuckyCount;
        IsCaught = isCaught;
        IsSuccess = isSuccess;
    }

    public IReadOnlyList<GuestStay> Stays { get; }
    public int Stars { get; }
    public int FloorLuckyCount { get; }
    public bool IsCaught { get; }
    public bool IsSuccess { get; }
}
