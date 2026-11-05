using NUnit.Framework;

public class HotelConstantsTests
{
    [Test]
    public void RoomCount_IsSixteen()
    {
        Assert.AreEqual(16, HotelConstants.ROOM_COUNT);
    }
}
