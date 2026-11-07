using System.Collections.Generic;
using NUnit.Framework;

public class NightResolverTests
{
    [Test]
    public void FirstNight_DesignedSolutionSucceeds()
    {
        HotelState state = new HotelState(TestNights.LoadAll()[0]);
        state.TrySetDigit(3, 2, '7');
        state.TryCheckIn(2);
        state.TryCheckIn(1);
        state.TryCheckIn(3);

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(6, result.Stars);
        Assert.IsTrue(result.IsSuccess);
    }

    [Test]
    public void Evaluate_CountsOnlyCheckedInGuests()
    {
        HotelState state = new HotelState(TestNights.LoadAll()[0]);
        state.TryCheckIn(2);

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(1, result.Stays.Count);
        Assert.AreEqual(2, result.Stars);
        Assert.IsFalse(result.IsSuccess);
    }

    [Test]
    public void FloorGoal_CountsRealFourthFloorOnly()
    {
        NightDef night = TestNights.Night(new List<int> { 1, 4 }, 1, TestNights.Believer(1, 9), TestNights.Believer(7, 4));
        night.FloorGoal = 1;
        HotelState state = new HotelState(night);
        state.TrySetDigit(7, 2, '7');
        state.TryCheckIn(0);
        state.TryCheckIn(7);

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(1, result.FloorLuckyCount);
        Assert.IsTrue(result.IsSuccess);
    }

    [Test]
    public void Caught_FailsNightEvenWithStars()
    {
        HotelState state = new HotelState(TestNights.LoadAll()[0]);
        state.TrySetDigit(3, 2, '7');
        state.TryCheckIn(2);
        state.TryCheckIn(1);
        state.TryCheckIn(3);
        for (int i = 0; i < state.Night.StrikeLimit; i++)
        {
            state.AddStrike();
        }

        NightResult result = NightResolver.Evaluate(state);

        Assert.IsTrue(result.IsCaught);
        Assert.IsFalse(result.IsSuccess);
    }
}
