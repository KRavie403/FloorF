using System.Collections.Generic;

public static class NightResolver
{
    public static NightResult Evaluate(HotelState state)
    {
        NightDef night = state.Night;
        List<GuestStay> stays = new List<GuestStay>(night.Guests.Count);
        int stars = 0;
        int floorLuckyCount = 0;
        for (int i = 0; i < night.Guests.Count; i++)
        {
            int roomIndex = state.GuestRooms[i];
            if (roomIndex == HotelState.UNASSIGNED)
            {
                continue;
            }

            GuestStay stay = new GuestStay(i, roomIndex, GuestScorer.Score(night.Guests[i], state.Rooms[roomIndex].CurrentPlate));
            stays.Add(stay);
            stars += stay.Stars;

            if (state.Rooms[roomIndex].IsFourthFloor && stay.Result >= EStayResult.Lucky)
            {
                floorLuckyCount++;
            }
        }

        bool isSuccess = state.IsAllCheckedIn
            && !state.IsCaught
            && stars >= night.StarGoal
            && floorLuckyCount >= night.FloorGoal;

        return new NightResult(stays, stars, floorLuckyCount, state.IsCaught, isSuccess);
    }
}
