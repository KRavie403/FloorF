using NUnit.Framework;

public class PlateTests
{
    [Test]
    public void CountDigit_CountsEveryMatchingPosition()
    {
        Assert.AreEqual(3, Plate.Parse("777").CountDigit(7));
        Assert.AreEqual(2, Plate.Parse("404").CountDigit(4));
    }

    [Test]
    public void FloorF_IsNotADigit()
    {
        Plate plate = Plate.Parse("F07");
        Assert.AreEqual(0, plate.CountDigit(4));
        Assert.AreEqual(7, plate.DigitSum);
    }

    [Test]
    public void DoorNumber_UsesLastTwoPositions()
    {
        Assert.AreEqual(7, Plate.Parse("107").DoorNumber);
        Assert.AreEqual(78, Plate.Parse("278").DoorNumber);
    }

    [TestCase(1, "F01")]
    [TestCase(4, "F04")]
    public void FourthFloor_StartsWithF(int door, string expected)
    {
        Assert.AreEqual(expected, new Room(4, door, false).InitialPlate.Text);
    }

    [Test]
    public void FourthFloor_StartsWithFourOnFinalNight()
    {
        Room room = new Room(4, 2, true);
        Assert.AreEqual("402", room.InitialPlate.Text);
        Assert.IsTrue(room.IsFirstCharLocked);
    }
}
