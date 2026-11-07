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
        List<int> limits = new List<int> { 0, 0, 1, 1, 2, 2, 2 };
        List<int> stars = new List<int> { 6, 9, 10, 15, 17, 21, 26 };
        List<int> floorGoals = new List<int> { 0, 0, 0, 2, 3, 4, 4 };

        for (int i = 0; i < nights.Count; i++)
        {
            Assert.AreEqual(i + 1, nights[i].Id);
            Assert.AreEqual(guests[i], nights[i].Guests.Count);
            Assert.AreEqual(screws[i], nights[i].Screws);
            Assert.AreEqual(limits[i], nights[i].SuspicionLimit);
            Assert.AreEqual(stars[i], nights[i].StarGoal);
            Assert.AreEqual(floorGoals[i], nights[i].FloorGoal);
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
