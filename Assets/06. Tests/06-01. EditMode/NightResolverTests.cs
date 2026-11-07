using System;
using System.Collections.Generic;
using NUnit.Framework;

public class NightResolverTests
{
    [Test]
    public void FirstNight_DesignedSolutionSucceeds()
    {
        HotelState state = new HotelState(TestNights.LoadAll()[0]);
        state.TryAssign(0, 2);
        state.TryAssign(1, 1);
        state.TrySetDigit(3, 2, '7');
        state.TryAssign(2, 3);

        NightResult result = NightResolver.Resolve(state, null);

        Assert.AreEqual(6, result.Stars);
        Assert.IsTrue(result.IsSuccess);
    }

    [Test]
    public void Resolve_RequiresEveryGuestAssigned()
    {
        HotelState state = new HotelState(TestNights.LoadAll()[0]);
        Assert.Throws<InvalidOperationException>(() => NightResolver.Resolve(state, null));
    }

    [Test]
    public void FloorGoal_CountsRealFourthFloorOnly()
    {
        NightDef night = TestNights.Night(new List<int> { 1, 4 }, 1, TestNights.Believer(1, 9), TestNights.Believer(7, 4));
        night.FloorGoal = 1;
        HotelState state = new HotelState(night);
        state.TryAssign(0, 0);
        state.TrySetDigit(7, 2, '7');
        state.TryAssign(1, 7);

        NightResult result = NightResolver.Resolve(state, null);

        Assert.AreEqual(1, result.FloorLuckyCount);
        Assert.IsTrue(result.IsSuccess);
    }

    [Test]
    public void SuspicionOverLimit_FailsNight()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 1, TestNights.Believer(9, 8));
        HotelState state = new HotelState(night);
        state.TryAssign(0, 0);
        state.TrySetDigit(0, 0, '9');

        Assert.IsFalse(NightResolver.Resolve(state, null).IsSuccess);
    }
}
