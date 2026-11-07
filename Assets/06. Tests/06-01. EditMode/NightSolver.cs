using System;

public class NightSolver
{
    private const float MOVE_ASSIGN_CHANCE = 0.6f;
    private const float START_TEMPERATURE = 1.5f;
    private const float MIN_TEMPERATURE = 0.02f;
    private const int FLOOR_GOAL_WEIGHT = 3;
    private const int SUSPICION_WEIGHT = 4;

    private readonly Random _random;

    public NightSolver(int seed)
    {
        _random = new Random(seed);
    }

    public HotelState Solve(NightDef night, int? fortune, int iterations, int restarts)
    {
        for (int restart = 0; restart < restarts; restart++)
        {
            HotelState state = CreateRandomState(night);
            double score = GetObjective(state, fortune, out bool isSuccess);
            if (isSuccess)
            {
                return state;
            }

            for (int i = 0; i < iterations; i++)
            {
                if (!TryMove(state))
                {
                    continue;
                }

                double nextScore = GetObjective(state, fortune, out isSuccess);
                if (isSuccess)
                {
                    return state;
                }

                double temperature = START_TEMPERATURE * (1.0 - (double)i / iterations) + MIN_TEMPERATURE;
                if (nextScore >= score || _random.NextDouble() < Math.Exp((nextScore - score) / temperature))
                {
                    score = nextScore;
                    state.ClearHistory();
                }
                else
                {
                    state.TryUndo();
                }
            }
        }

        return null;
    }

    private HotelState CreateRandomState(NightDef night)
    {
        HotelState state = new HotelState(night);
        for (int guest = 0; guest < night.Guests.Count; guest++)
        {
            int room;
            do
            {
                room = _random.Next(state.Rooms.Count);
            }
            while (HasGuest(state, room));

            state.TryAssign(guest, room);
        }

        state.ClearHistory();
        return state;
    }

    private static bool HasGuest(HotelState state, int room)
    {
        foreach (int assignedRoom in state.GuestRooms)
        {
            if (assignedRoom == room)
            {
                return true;
            }
        }

        return false;
    }

    private bool TryMove(HotelState state)
    {
        if (_random.NextDouble() < MOVE_ASSIGN_CHANCE)
        {
            return state.TryAssign(_random.Next(state.GuestRooms.Count), _random.Next(state.Rooms.Count));
        }

        char digit = (char)('0' + _random.Next(10));
        return state.TrySetDigit(_random.Next(state.Rooms.Count), _random.Next(Plate.LENGTH), digit);
    }

    private static double GetObjective(HotelState state, int? fortune, out bool isSuccess)
    {
        NightResult result = NightResolver.Resolve(state, fortune);
        NightDef night = state.Night;
        isSuccess = result.IsSuccess;

        return result.Stars
            + Math.Min(result.FloorLuckyCount, night.FloorGoal) * FLOOR_GOAL_WEIGHT
            - Math.Max(0, result.Suspicion - night.SuspicionLimit) * SUSPICION_WEIGHT;
    }
}
