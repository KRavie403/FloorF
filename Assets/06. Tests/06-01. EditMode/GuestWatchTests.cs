using System.Collections.Generic;
using NUnit.Framework;

public class GuestWatchTests
{
    private const float STEP = 0.05f;
    private const int SEED = 7;

    private static HotelState CreateState(List<int> floors, int guestCount, float awake, float interval)
    {
        GuestDef[] guests = new GuestDef[guestCount];
        for (int i = 0; i < guestCount; i++)
        {
            guests[i] = TestNights.Believer(7, 4);
        }

        NightDef night = TestNights.Night(floors, 1, guests);
        night.AwakeSeconds = awake;
        night.PeekIntervalSeconds = interval;
        night.PeekSeconds = 2f;
        night.PeekWarningSeconds = 0.5f;
        return new HotelState(night);
    }

    private static GuestWatch CheckInAll(HotelState state, List<int> rooms)
    {
        GuestWatch watch = new GuestWatch(state, SEED);
        foreach (int room in rooms)
        {
            state.TryCheckIn(room);
            watch.OnCheckIn(room);
        }

        return watch;
    }

    [Test]
    public void CheckedInGuest_IsAwakeThenSleeps()
    {
        HotelState state = CreateState(new List<int> { 1 }, 1, 2f, 100f);
        GuestWatch watch = CheckInAll(state, new List<int> { 0 });
        Assert.IsTrue(watch.IsAwake(0));
        Assert.IsFalse(watch.CanTouch(0));
        watch.Tick(1f);
        Assert.IsTrue(watch.IsAwake(0));
        watch.Tick(1.1f);
        Assert.IsFalse(watch.IsAwake(0));
        Assert.IsTrue(watch.CanTouch(0));
    }

    [Test]
    public void EmptyFloor_NeverPeeks()
    {
        HotelState state = CreateState(new List<int> { 1 }, 1, 1f, 1f);
        GuestWatch watch = new GuestWatch(state, SEED);
        for (float time = 0f; time < 30f; time += STEP)
        {
            watch.Tick(STEP);
            Assert.IsFalse(watch.IsFloorWatched(1));
            Assert.IsTrue(watch.CanTouch(1));
        }
    }

    [Test]
    public void Floor_HasAtMostOnePeekAndWarnsFirst()
    {
        HotelState state = CreateState(new List<int> { 1 }, 4, 0.5f, 1f);
        GuestWatch watch = CheckInAll(state, new List<int> { 0, 1, 2, 3 });
        bool hasPeeked = false;
        List<bool> wasWarned = new List<bool> { false, false, false, false };
        for (float time = 0f; time < 60f; time += STEP)
        {
            watch.Tick(STEP);
            int peeking = 0;
            for (int room = 0; room < 4; room++)
            {
                if (watch.IsWarning(room))
                {
                    wasWarned[room] = true;
                    Assert.IsFalse(watch.IsFloorWatched(1));
                }

                if (watch.IsPeeking(room))
                {
                    peeking++;
                    hasPeeked = true;
                    Assert.IsTrue(wasWarned[room]);
                    Assert.IsTrue(watch.IsAwake(room));
                    Assert.IsTrue(watch.IsFloorWatched(1));
                    Assert.AreEqual(room, watch.GetPeekRoom(1));
                    Assert.IsTrue(watch.CanTouch(room));
                }
            }

            Assert.LessOrEqual(peeking, 1);
        }

        Assert.IsTrue(hasPeeked);
    }

    [Test]
    public void Guest_OnlyCatchesChangesToTheirOwnPlate()
    {
        HotelState state = CreateState(new List<int> { 1 }, 1, 0.5f, 1f);
        GuestWatch watch = CheckInAll(state, new List<int> { 0 });
        bool hasPeeked = false;
        for (float time = 0f; time < 30f; time += STEP)
        {
            watch.Tick(STEP);
            Assert.AreEqual(watch.IsPeeking(0), watch.IsCatching(0));
            Assert.IsFalse(watch.IsCatching(1));
            hasPeeked |= watch.IsPeeking(0);
        }

        Assert.IsTrue(hasPeeked);
    }

    [Test]
    public void Peek_WatchesOnlyItsOwnFloor()
    {
        HotelState state = CreateState(new List<int> { 1, 2 }, 1, 0.5f, 1f);
        GuestWatch watch = CheckInAll(state, new List<int> { 0 });
        bool hasWatchedFirst = false;
        for (float time = 0f; time < 30f; time += STEP)
        {
            watch.Tick(STEP);
            hasWatchedFirst |= watch.IsFloorWatched(1);
            Assert.IsFalse(watch.IsFloorWatched(2));
        }

        Assert.IsTrue(hasWatchedFirst);
    }
}
