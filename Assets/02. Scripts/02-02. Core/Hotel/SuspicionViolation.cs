public class SuspicionViolation
{
    public SuspicionViolation(int roomIndex, EViolationType type, int points)
    {
        RoomIndex = roomIndex;
        Type = type;
        Points = points;
    }

    public int RoomIndex { get; }
    public EViolationType Type { get; }
    public int Points { get; }
}
