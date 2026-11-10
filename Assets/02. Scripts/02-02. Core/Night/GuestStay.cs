using System;

public class GuestStay
{
    public GuestStay(int guestIndex, int roomIndex, int score)
    {
        GuestIndex = guestIndex;
        RoomIndex = roomIndex;
        Score = score;
        Result = GuestScorer.GetResult(score);
    }

    public int GuestIndex { get; }
    public int RoomIndex { get; }
    public int Score { get; }
    public EStayResult Result { get; private set; }
    public int Stars => GuestScorer.GetStars(Result);

    public void Downgrade(int steps)
    {
        int result = Math.Max((int)EStayResult.Scared, (int)Result - steps);
        Result = (EStayResult)result;
    }
}
