using NUnit.Framework;

public class NightSolverTests
{
    private const int SEED = 12345;
    private const int ITERATIONS = 20000;
    private const int RESTARTS = 8;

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
}
