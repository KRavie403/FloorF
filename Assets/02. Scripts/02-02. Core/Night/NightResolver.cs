using System;
using System.Collections.Generic;

public static class NightResolver
{
    public static NightResult Resolve(HotelState state, int? fortune)
    {
        if (!state.IsAllAssigned)
        {
            throw new InvalidOperationException("Every guest must be assigned before lights out.");
        }

        return Evaluate(state, fortune);
    }

    public static NightResult Evaluate(HotelState state, int? fortune)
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

            int score = GuestScorer.Score(night.Guests[i], state.Rooms[roomIndex].CurrentPlate, fortune);
            GuestStay stay = new GuestStay(i, roomIndex, score);
            stays.Add(stay);
            stars += stay.Stars;

            if (state.Rooms[roomIndex].IsFourthFloor && stay.Result >= EStayResult.Lucky)
            {
                floorLuckyCount++;
            }
        }

        int suspicion = SuspicionEvaluator.Evaluate(state).Total;
        bool isSuccess = state.IsAllAssigned
            && stars >= night.StarGoal
            && suspicion <= night.SuspicionLimit
            && floorLuckyCount >= night.FloorGoal;

        return new NightResult(stays, stars, floorLuckyCount, suspicion, isSuccess);
    }
}
