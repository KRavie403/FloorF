using System.Collections.Generic;

public class NightResult
{
    public NightResult(List<GuestStay> stays, int stars, int bonusStars, List<int> fullFloors, int floorLuckyCount, bool isCaught, bool isSuccess)
    {
        Stays = stays;
        Stars = stars;
        BonusStars = bonusStars;
        FullFloors = fullFloors;
        FloorLuckyCount = floorLuckyCount;
        IsCaught = isCaught;
        IsSuccess = isSuccess;
    }

    public IReadOnlyList<GuestStay> Stays { get; }
    public int Stars { get; }
    public int BonusStars { get; }
    public IReadOnlyList<int> FullFloors { get; }
    public int FloorLuckyCount { get; }
    public bool IsCaught { get; }
    public bool IsSuccess { get; }
}
