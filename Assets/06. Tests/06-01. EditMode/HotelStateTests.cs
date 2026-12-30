using System.Collections.Generic;
using NUnit.Framework;

public class HotelStateTests
{
    private static HotelState CreateState(int screws)
    {
        return new HotelState(TestNights.Night(new List<int> { 1, 4 }, screws, TestNights.Believer(7, 4), TestNights.Believer(2, 4)));
    }

    [Test]
    public void SetDigit_SpendsOneScrew()
    {
        HotelState state = CreateState(1);
        Assert.IsTrue(state.TrySetDigit(3, 2, '7'));
        Assert.AreEqual("107", state.Rooms[3].CurrentPlate.Text);
        Assert.AreEqual(0, state.RemainingScrews);
    }

    [Test]
    public void SameSlotChangedTwice_CostsOneScrew()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(3, 2, '7');
        Assert.IsTrue(state.TrySetDigit(3, 2, '8'));
        Assert.AreEqual(1, state.ScrewsUsed);
    }

    [Test]
    public void RestoringOriginalValue_RefundsScrew()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(3, 2, '7');
        Assert.IsTrue(state.TrySetDigit(3, 2, '4'));
        Assert.AreEqual(1, state.RemainingScrews);
    }

    [Test]
    public void SetDigit_FailsWithoutScrews()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(3, 2, '7');
        Assert.IsFalse(state.CanSetDigit(2, 2, '9'));
        Assert.IsFalse(state.TrySetDigit(2, 2, '9'));
    }

    [Test]
    public void SetDigit_RejectsANumberAnotherRoomHas()
    {
        HotelState state = CreateState(2);
        Assert.IsTrue(state.IsTaken(0, 2, '2'));
        Assert.IsFalse(state.TrySetDigit(0, 2, '2'));
        Assert.AreEqual("101", state.Rooms[0].CurrentPlate.Text);
    }

    [Test]
    public void SetDigit_IgnoresRoomOrder()
    {
        HotelState state = CreateState(2);
        Assert.IsTrue(state.TrySetDigit(0, 0, '9'));
        Assert.IsTrue(state.TrySetDigit(1, 2, '0'));
        Assert.AreEqual("901", state.Rooms[0].CurrentPlate.Text);
        Assert.AreEqual("100", state.Rooms[1].CurrentPlate.Text);
    }

    [Test]
    public void StartingComplaints_CountTowardTheLimitAndSurviveReset()
    {
        NightDef night = TestNights.Night(new List<int> { 1 }, 1, TestNights.Believer(7, 4));
        night.StrikeLimit = 3;
        HotelState state = new HotelState(night, 2);
        Assert.AreEqual(2, state.Strikes);
        Assert.IsFalse(state.IsCaught);
        state.AddStrike();
        Assert.IsTrue(state.IsCaught);
        state.ResetNight();
        Assert.AreEqual(2, state.Strikes);
    }

    [Test]
    public void FloorF_CanOnlyBeRestoredOnItsOwnSlot()
    {
        HotelState state = CreateState(2);
        Assert.IsFalse(state.TrySetDigit(0, 0, 'F'));
        Assert.IsTrue(state.TrySetDigit(7, 0, '9'));
        Assert.IsTrue(state.TrySetDigit(7, 0, 'F'));
        Assert.AreEqual(0, state.ScrewsUsed);
    }

    [Test]
    public void LockedFloor4_CannotChangeFirstChar()
    {
        NightDef night = TestNights.Night(new List<int> { 4 }, 2, TestNights.Believer(4, 9));
        night.IsFloor4Locked = true;
        HotelState state = new HotelState(night);
        Assert.IsFalse(state.TrySetDigit(3, 0, '9'));
        Assert.IsTrue(state.TrySetDigit(3, 2, '9'));
    }

    [Test]
    public void CheckIn_TakesGuestsInArrivalOrder()
    {
        HotelState state = CreateState(1);
        Assert.AreEqual(0, state.NextGuestIndex);
        Assert.IsTrue(state.TryCheckIn(2));
        Assert.AreEqual(1, state.NextGuestIndex);
        Assert.AreEqual(2, state.GuestRooms[0]);
        Assert.IsTrue(state.TryCheckIn(1));
        Assert.IsTrue(state.IsAllCheckedIn);
        Assert.AreEqual(-1, state.NextGuestIndex);
        Assert.IsFalse(state.TryCheckIn(0));
    }

    [Test]
    public void CheckIn_FailsOnOccupiedRoom()
    {
        HotelState state = CreateState(1);
        state.TryCheckIn(2);
        Assert.IsFalse(state.TryCheckIn(2));
        Assert.AreEqual(1, state.NextGuestIndex);
    }

    [Test]
    public void OccupiedRoom_PlateCanChangeAndScoreFollows()
    {
        HotelState state = CreateState(1);
        state.TryCheckIn(3);
        Assert.IsTrue(state.IsOccupied(3));
        Assert.AreEqual(0, NightResolver.Evaluate(state).Stars);
        Assert.IsTrue(state.TrySetDigit(3, 2, '7'));
        Assert.AreEqual(2, NightResolver.Evaluate(state).Stars);
    }

    [Test]
    public void JackpotGuest_GivesOneScrew()
    {
        HotelState state = new HotelState(TestNights.Night(new List<int> { 1 }, 3, TestNights.Believer(7, 4)));
        state.TrySetDigit(3, 0, '7');
        state.TrySetDigit(3, 1, '7');
        state.TrySetDigit(3, 2, '7');
        Assert.AreEqual(0, state.RemainingScrews);
        state.TryCheckIn(3);
        Assert.AreEqual(1, state.JackpotCount);
        Assert.AreEqual(1, state.RemainingScrews);
    }

    [Test]
    public void Strikes_CatchAtLimit()
    {
        HotelState state = CreateState(1);
        state.Night.StrikeLimit = 2;
        state.AddStrike();
        Assert.IsFalse(state.IsCaught);
        state.AddStrike();
        Assert.IsTrue(state.IsCaught);
    }

    [Test]
    public void ResetNight_RestoresEverything()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(3, 2, '7');
        state.TryCheckIn(0);
        state.AddStrike();
        state.ResetNight();
        Assert.AreEqual(0, state.ScrewsUsed);
        Assert.AreEqual(HotelState.UNASSIGNED, state.GuestRooms[0]);
        Assert.AreEqual(0, state.Strikes);
        Assert.AreEqual(0, state.NextGuestIndex);
    }
}
