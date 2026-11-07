public class Room
{
    private const int FOUR_FLOOR = 4;

    public Room(int floor, int door, bool isFloor4Locked)
    {
        Floor = floor;
        Door = door;
        IsFirstCharLocked = floor == FOUR_FLOOR && isFloor4Locked;

        char first = floor == FOUR_FLOOR && !isFloor4Locked ? Plate.FLOOR_F : (char)('0' + floor);
        InitialPlate = new Plate(first, '0', (char)('0' + door));
        CurrentPlate = InitialPlate;
    }

    public int Floor { get; }
    public int Door { get; }
    public bool IsFirstCharLocked { get; }
    public Plate InitialPlate { get; }
    public Plate CurrentPlate { get; private set; }
    public int ChangeCount => CurrentPlate.CountDifferences(InitialPlate);
    public bool IsFourthFloor => Floor == FOUR_FLOOR;

    public void SetPlate(Plate plate)
    {
        CurrentPlate = plate;
    }
}
