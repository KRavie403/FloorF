using System.Collections.Generic;
using NUnit.Framework;

public class NightDataTests
{
    [Test]
    public void AllNights_LoadWithDesignValues()
    {
        List<NightDef> nights = TestNights.LoadAll();
        Assert.AreEqual(7, nights.Count);

        List<int> guests = new List<int> { 3, 5, 7, 10, 12, 14, 16 };
        List<int> screws = new List<int> { 1, 2, 3, 3, 4, 5, 5 };
        List<int> stars = new List<int> { 6, 9, 11, 16, 19, 23, 27 };
        List<int> floorGoals = new List<int> { 0, 0, 0, 2, 3, 4, 4 };
        List<float> peekIntervals = new List<float> { 8f, 7f, 6.5f, 6f, 5.5f, 5f, 4.5f };
        List<int> strikeLimits = new List<int> { 2, 2, 2, 2, 2, 3, 3 };

        for (int i = 0; i < nights.Count; i++)
        {
            Assert.AreEqual(i + 1, nights[i].Id);
            Assert.AreEqual(guests[i], nights[i].Guests.Count);
            Assert.AreEqual(screws[i], nights[i].Screws);
            Assert.AreEqual(stars[i], nights[i].StarGoal);
            Assert.AreEqual(floorGoals[i], nights[i].FloorGoal);
            Assert.AreEqual(peekIntervals[i], nights[i].PeekIntervalSeconds, 0.0001f);
            Assert.AreEqual(3.5f, nights[i].AwakeSeconds, 0.0001f);
            Assert.AreEqual(2f, nights[i].PeekSeconds, 0.0001f);
            Assert.AreEqual(1.6f, nights[i].PeekWarningSeconds, 0.0001f);
            Assert.AreEqual(1.2f, nights[i].UnscrewSeconds, 0.0001f);
            Assert.AreEqual(strikeLimits[i], nights[i].StrikeLimit);
        }

        Assert.IsTrue(nights[6].IsFloor4Locked);
    }

    [Test]
    public void EveryGuest_HasKnownType()
    {
        foreach (NightDef night in TestNights.LoadAll())
        {
            foreach (GuestDef guest in night.Guests)
            {
                Assert.DoesNotThrow(() => { EGuestType type = guest.GuestType; });
            }
        }
    }
}
