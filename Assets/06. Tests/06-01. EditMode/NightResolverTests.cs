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
    public void Evaluate_CountsScaredGuestsForTomorrow()
    {
        HotelState state = new HotelState(TestNights.LoadAll()[0]);
        state.TryCheckIn(3);

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(EStayResult.Scared, result.Stays[0].Result);
        Assert.AreEqual(1, result.ScaredCount);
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
    public void FullFloor_AllLuckyAddsBonusStars()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 0, TestNights.Believer(1, 9), TestNights.Believer(1, 9), TestNights.Believer(1, 9), TestNights.Believer(1, 9));
        HotelState state = new HotelState(night);
        for (int room = 0; room < 4; room++)
        {
            state.TryCheckIn(room);
        }

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(NightResolver.FLOOR_BONUS_STARS, result.BonusStars);
        Assert.AreEqual(8 + NightResolver.FLOOR_BONUS_STARS, result.Stars);
        CollectionAssert.AreEqual(new List<int> { 1 }, result.FullFloors);
    }

    [Test]
    public void FullFloor_EmptyRoomGivesNoBonus()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 0, TestNights.Believer(1, 9), TestNights.Believer(1, 9), TestNights.Believer(1, 9));
        HotelState state = new HotelState(night);
        for (int room = 0; room < 3; room++)
        {
            state.TryCheckIn(room);
        }

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(0, result.BonusStars);
        Assert.AreEqual(6, result.Stars);
    }

    [Test]
    public void FullFloor_CalmGuestGivesNoBonus()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 0, TestNights.Guest("skeptic"), TestNights.Believer(1, 9), TestNights.Believer(1, 9), TestNights.Believer(1, 9));
        HotelState state = new HotelState(night);
        for (int room = 0; room < 4; room++)
        {
            state.TryCheckIn(room);
        }

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(0, result.BonusStars);
    }

    [Test]
    public void Sleeper_ScaredNeighborDowngradesResult()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 0, TestNights.Sleeper(1, 9), TestNights.Believer(9, 1));
        HotelState state = new HotelState(night);
        state.TryCheckIn(0);
        state.TryCheckIn(1);

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(EStayResult.Calm, result.Stays[0].Result);
        Assert.AreEqual(EStayResult.Scared, result.Stays[1].Result);
    }

    [Test]
    public void Sleeper_FarScaredGuestDoesNotMatter()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 0, TestNights.Sleeper(1, 9), TestNights.Believer(9, 1));
        HotelState state = new HotelState(night);
        state.TryCheckIn(0);
        state.TryCheckIn(2);

        NightResult result = NightResolver.Evaluate(state);

        Assert.AreEqual(EStayResult.Lucky, result.Stays[0].Result);
    }

    [Test]
    public void Sleeper_ScoresLikeBeliever()
    {
        Plate plate = new Plate('1', '0', '1');

        Assert.AreEqual(GuestScorer.Score(TestNights.Believer(1, 9), plate), GuestScorer.Score(TestNights.Sleeper(1, 9), plate));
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
