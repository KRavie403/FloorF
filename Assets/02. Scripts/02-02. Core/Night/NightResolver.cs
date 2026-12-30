using System;
using System.Collections.Generic;

public static class NightResolver
{
    public const int FLOOR_BONUS_STARS = 2;

    public static NightResult Evaluate(HotelState state)
    {
        NightDef night = state.Night;
        List<GuestStay> stays = new List<GuestStay>(night.Guests.Count);
        for (int i = 0; i < night.Guests.Count; i++)
        {
            int roomIndex = state.GuestRooms[i];
            if (roomIndex == HotelState.UNASSIGNED)
            {
                continue;
            }

            stays.Add(new GuestStay(i, roomIndex, GuestScorer.Score(night.Guests[i], state.Rooms[roomIndex].CurrentPlate)));
        }

        ApplySleeperPenalty(state, stays);

        int stars = 0;
        int floorLuckyCount = 0;
        int scaredCount = 0;
        foreach (GuestStay stay in stays)
        {
            stars += stay.Stars;
            if (stay.Result == EStayResult.Scared)
            {
                scaredCount++;
            }

            if (state.Rooms[stay.RoomIndex].IsFourthFloor && stay.Result >= EStayResult.Lucky)
            {
                floorLuckyCount++;
            }
        }

        List<int> fullFloors = FindFullFloors(state, stays);
        int bonusStars = fullFloors.Count * FLOOR_BONUS_STARS;
        stars += bonusStars;

        bool isSuccess = state.IsAllCheckedIn
            && !state.IsCaught
            && stars >= night.StarGoal
            && floorLuckyCount >= night.FloorGoal;

        return new NightResult(stays, stars, bonusStars, fullFloors, floorLuckyCount, scaredCount, state.IsCaught, isSuccess);
    }

    private static void ApplySleeperPenalty(HotelState state, List<GuestStay> stays)
    {
        List<int> steps = new List<int>(stays.Count);
        for (int i = 0; i < stays.Count; i++)
        {
            steps.Add(0);
            if (state.Night.Guests[stays[i].GuestIndex].GuestType != EGuestType.Sleeper)
            {
                continue;
            }

            Room room = state.Rooms[stays[i].RoomIndex];
            foreach (GuestStay other in stays)
            {
                Room otherRoom = state.Rooms[other.RoomIndex];
                bool isNeighbor = otherRoom.Floor == room.Floor && Math.Abs(otherRoom.Door - room.Door) == 1;
                if (isNeighbor && other.Result == EStayResult.Scared)
                {
                    steps[i]++;
                }
            }
        }

        for (int i = 0; i < stays.Count; i++)
        {
            stays[i].Downgrade(steps[i]);
        }
    }

    private static List<int> FindFullFloors(HotelState state, List<GuestStay> stays)
    {
        List<int> fullFloors = new List<int>();
        foreach (int floor in state.Night.Floors)
        {
            int luckyRooms = 0;
            foreach (GuestStay stay in stays)
            {
                if (state.Rooms[stay.RoomIndex].Floor == floor && stay.Result >= EStayResult.Lucky)
                {
                    luckyRooms++;
                }
            }

            if (luckyRooms == HotelConstants.ROOMS_PER_FLOOR)
            {
                fullFloors.Add(floor);
            }
        }

        return fullFloors;
    }
}
