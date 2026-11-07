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
        Assert.IsFalse(state.TrySetDigit(2, 2, '9'));
    }

    [Test]
    public void FloorF_CanOnlyBeRestoredOnItsOwnSlot()
    {
        HotelState state = CreateState(2);
        Assert.IsFalse(state.TrySetDigit(0, 0, 'F'));
        Assert.IsTrue(state.TrySetDigit(4, 0, '9'));
        Assert.IsTrue(state.TrySetDigit(4, 0, 'F'));
        Assert.AreEqual(0, state.ScrewsUsed);
    }

    [Test]
    public void LockedFloor4_CannotChangeFirstChar()
    {
        NightDef night = TestNights.Night(new List<int> { 4 }, 2, TestNights.Believer(4, 9));
        night.IsFloor4Locked = true;
        HotelState state = new HotelState(night);
        Assert.IsFalse(state.TrySetDigit(0, 0, '9'));
        Assert.IsTrue(state.TrySetDigit(0, 2, '9'));
    }

    [Test]
    public void AssignToOccupiedRoom_SwapsGuests()
    {
        HotelState state = CreateState(1);
        state.TryAssign(0, 0);
        state.TryAssign(1, 1);
        Assert.IsTrue(state.TryAssign(0, 1));
        Assert.AreEqual(1, state.GuestRooms[0]);
        Assert.AreEqual(0, state.GuestRooms[1]);
    }

    [Test]
    public void AssignFromQueueToOccupiedRoom_ReturnsOccupantToQueue()
    {
        HotelState state = CreateState(1);
        state.TryAssign(0, 0);
        state.TryAssign(1, 0);
        Assert.AreEqual(HotelState.UNASSIGNED, state.GuestRooms[0]);
        Assert.IsFalse(state.IsAllAssigned);
    }

    [Test]
    public void Undo_RestoresPlateAndAssignment()
    {
        HotelState state = CreateState(1);
        state.TryAssign(0, 0);
        state.TrySetDigit(3, 2, '7');
        Assert.IsTrue(state.TryUndo());
        Assert.AreEqual("104", state.Rooms[3].CurrentPlate.Text);
        Assert.IsTrue(state.TryUndo());
        Assert.AreEqual(HotelState.UNASSIGNED, state.GuestRooms[0]);
        Assert.IsFalse(state.TryUndo());
    }

    [Test]
    public void ResetNight_RestoresEverything()
    {
        HotelState state = CreateState(1);
        state.TryAssign(0, 0);
        state.TrySetDigit(3, 2, '7');
        state.ResetNight();
        Assert.AreEqual(0, state.ScrewsUsed);
        Assert.AreEqual(HotelState.UNASSIGNED, state.GuestRooms[0]);
        Assert.IsFalse(state.CanUndo);
    }
}
