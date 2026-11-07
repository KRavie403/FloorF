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

        NightDef night = state.Night;
        List<int> scores = new List<int>(night.Guests.Count);
        for (int i = 0; i < night.Guests.Count; i++)
        {
            Plate plate = state.Rooms[state.GuestRooms[i]].CurrentPlate;
            scores.Add(GuestScorer.Score(night.Guests[i], plate, fortune));
        }

        List<GuestStay> stays = new List<GuestStay>(scores.Count);
        int stars = 0;
        int floorLuckyCount = 0;
        for (int i = 0; i < scores.Count; i++)
        {
            GuestStay stay = new GuestStay(i, state.GuestRooms[i], scores[i]);
            stays.Add(stay);
            stars += stay.Stars;

            if (state.Rooms[stay.RoomIndex].IsFourthFloor && stay.Result >= EStayResult.Lucky)
            {
                floorLuckyCount++;
            }
        }

        int suspicion = SuspicionEvaluator.Evaluate(state).Total;
        bool isSuccess = stars >= night.StarGoal
            && suspicion <= night.SuspicionLimit
            && floorLuckyCount >= night.FloorGoal;

        return new NightResult(stays, stars, floorLuckyCount, suspicion, isSuccess);
    }
}
