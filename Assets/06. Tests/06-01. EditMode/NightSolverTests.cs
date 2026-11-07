using System.Collections.Generic;
using NUnit.Framework;

public class NightSolverTests
{
    private const int SEED = 12345;
    private const int ITERATIONS = 200000;
    private const int RESTARTS = 8;

    [Test]
    public void EveryNight_IsSolvableForEveryFortune()
    {
        NightSolver solver = new NightSolver(SEED);
        foreach (NightDef night in TestNights.LoadAll())
        {
            List<int?> fortunes = new List<int?>();
            foreach (int candidate in night.FortuneCandidates)
            {
                fortunes.Add(candidate);
            }

            if (fortunes.Count == 0)
            {
                fortunes.Add(null);
            }

            foreach (int? fortune in fortunes)
            {
                HotelState state = solver.Solve(night, fortune, ITERATIONS, RESTARTS);
                Assert.IsNotNull(state, $"Night {night.Id}, fortune {fortune}");
                Assert.IsTrue(NightResolver.Resolve(state, fortune).IsSuccess);
                Assert.LessOrEqual(state.ScrewsUsed, night.Screws);
            }
        }
    }

    [Test]
    public void FirstNight_NeedsAPlateChange()
    {
        NightDef night = TestNights.LoadAll()[0];
        int best = 0;

        for (int first = 0; first < 4; first++)
        {
            for (int second = 0; second < 4; second++)
            {
                for (int third = 0; third < 4; third++)
                {
                    if (first == second || first == third || second == third)
                    {
                        continue;
                    }

                    HotelState state = new HotelState(night);
                    state.TryAssign(0, first);
                    state.TryAssign(1, second);
                    state.TryAssign(2, third);
                    int stars = NightResolver.Resolve(state, null).Stars;
                    best = stars > best ? stars : best;
                }
            }
        }

        Assert.Less(best, night.StarGoal);
    }
}
