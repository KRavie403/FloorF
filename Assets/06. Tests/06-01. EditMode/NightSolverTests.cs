using System;
using System.Collections.Generic;
using NUnit.Framework;

public class NightSolverTests
{
    private const int SEED = 12345;
    private const int ITERATIONS = 20000;
    private const int RESTARTS = 8;
    private const int MIN_STRIKE_LIMIT = 2;
    private const int NO_GUESTS = -1;
    private const int SCARED_ITERATIONS = 3000;
    private const int SCARED_RESTARTS = 3;

    [Test]
    public void EveryNight_IsSolvable()
    {
        NightSolver solver = new NightSolver(SEED);
        foreach (NightDef night in TestNights.LoadAll())
        {
            HotelState state = solver.Solve(night, ITERATIONS, RESTARTS);
            Assert.IsNotNull(state, $"Night {night.Id}");
            Assert.IsTrue(state.IsAllCheckedIn, $"Night {night.Id}");
            Assert.IsTrue(NightResolver.Evaluate(state).IsSuccess, $"Night {night.Id}");
            Assert.LessOrEqual(state.ScrewsUsed, night.Screws);
        }
    }

    [Test]
    public void EveryNight_NeedsAPlateChange()
    {
        NightSolver solver = new NightSolver(SEED);
        foreach (NightDef night in TestNights.LoadAll())
        {
            Assert.IsNull(solver.Solve(night, ITERATIONS, RESTARTS, 0), $"Night {night.Id}");
        }
    }

    // Yesterday's scared guests complain today, so no night may start at its limit.
    [Test]
    public void StrikeLimits_FollowYesterdaysMostScaredGuests()
    {
        List<NightDef> nights = TestNights.LoadAll();
        NightSolver solver = new NightSolver(SEED);
        int yesterdayScared = NO_GUESTS;
        foreach (NightDef night in nights)
        {
            int minimum = Math.Max(yesterdayScared + 1, MIN_STRIKE_LIMIT);
            Assert.GreaterOrEqual(night.StrikeLimit, minimum, $"Night {night.Id}");
            yesterdayScared = solver.FindMaxScared(night, SCARED_ITERATIONS, SCARED_RESTARTS);
            Assert.GreaterOrEqual(yesterdayScared, 0, $"Night {night.Id}");
        }
    }
}
