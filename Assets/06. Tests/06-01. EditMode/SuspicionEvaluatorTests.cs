using System.Collections.Generic;
using NUnit.Framework;

public class SuspicionEvaluatorTests
{
    private static HotelState CreateState(int screws, params GuestDef[] guests)
    {
        return new HotelState(TestNights.Night(new List<int> { 1, 2, 4 }, screws, guests));
    }

    [Test]
    public void InitialPlates_HaveNoSuspicion()
    {
        Assert.AreEqual(0, SuspicionEvaluator.Evaluate(CreateState(0)).Total);
    }

    [Test]
    public void AscendingEdit_HasNoSuspicion()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(3, 2, '7');
        Assert.AreEqual(0, SuspicionEvaluator.Evaluate(state).Total);
    }

    [Test]
    public void FloorMismatch_AddsOne()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(0, 0, '3');
        Assert.AreEqual(1, SuspicionEvaluator.Evaluate(state).Total);
    }

    [Test]
    public void OrderViolation_AddsOnePerPair()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(1, 2, '7');
        Assert.AreEqual(1, SuspicionEvaluator.Evaluate(state).Total);
    }

    [Test]
    public void EqualDoorNumbers_CountAsOrderViolationAndDuplicate()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(1, 2, '3');
        SuspicionReport report = SuspicionEvaluator.Evaluate(state);
        Assert.AreEqual(EViolationType.OrderViolation, report.Violations[0].Type);
        Assert.AreEqual(3, report.Total);
    }

    [Test]
    public void DuplicateNumber_AddsTwoOnTopOfFloorMismatch()
    {
        HotelState state = CreateState(1);
        state.TrySetDigit(4, 0, '1');
        Assert.AreEqual(3, SuspicionEvaluator.Evaluate(state).Total);
    }

    [Test]
    public void FloorF_AndFourAreBothValidOnFourthFloor()
    {
        HotelState state = CreateState(1);
        Assert.AreEqual(0, SuspicionEvaluator.Evaluate(state).Total);
        state.TrySetDigit(8, 0, '4');
        Assert.AreEqual(0, SuspicionEvaluator.Evaluate(state).Total);
    }

    [Test]
    public void Auditor_DoublesOrderOnTheirFloorOnly()
    {
        HotelState state = CreateState(1, TestNights.Guest("auditor"));
        state.TrySetDigit(1, 2, '7');
        state.TryAssign(0, 5);
        Assert.AreEqual(1, SuspicionEvaluator.Evaluate(state).Total);
        state.TryAssign(0, 0);
        Assert.AreEqual(2, SuspicionEvaluator.Evaluate(state).Total);
    }

    [Test]
    public void Auditor_DoesNotDoubleDuplicates()
    {
        HotelState state = CreateState(1, TestNights.Guest("auditor"));
        state.TrySetDigit(4, 0, '1');
        state.TryAssign(0, 8);
        Assert.AreEqual(3, SuspicionEvaluator.Evaluate(state).Total);
        state.TryAssign(0, 4);
        Assert.AreEqual(4, SuspicionEvaluator.Evaluate(state).Total);
    }
}
