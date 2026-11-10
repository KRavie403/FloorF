using System.Collections.Generic;

public class HotelState
{
    public const int UNASSIGNED = -1;

    private readonly List<Room> _rooms = new List<Room>();
    private readonly List<int> _guestRooms = new List<int>();
    private int _checkedInCount;

    public HotelState(NightDef night)
    {
        Night = night;
        foreach (int floor in night.Floors)
        {
            for (int door = 1; door <= HotelConstants.ROOMS_PER_FLOOR; door++)
            {
                _rooms.Add(new Room(floor, door, night.IsFloor4Locked));
            }
        }

        for (int i = 0; i < night.Guests.Count; i++)
        {
            _guestRooms.Add(UNASSIGNED);
        }
    }

    public NightDef Night { get; }
    public IReadOnlyList<Room> Rooms => _rooms;
    public IReadOnlyList<int> GuestRooms => _guestRooms;
    public int Strikes { get; private set; }
    public int JackpotCount { get; private set; }
    public int RemainingScrews => Night.Screws + JackpotCount - ScrewsUsed;
    public int NextGuestIndex => IsAllCheckedIn ? -1 : _checkedInCount;
    public bool IsAllCheckedIn => _checkedInCount >= _guestRooms.Count;
    public bool IsCaught => Strikes >= Night.StrikeLimit;

    public int ScrewsUsed
    {
        get
        {
            int used = 0;
            foreach (Room room in _rooms)
            {
                used += room.ChangeCount;
            }

            return used;
        }
    }

    public bool IsOccupied(int roomIndex)
    {
        return _guestRooms.Contains(roomIndex);
    }

    public bool CanSetDigit(int roomIndex, int position, char digit)
    {
        if (roomIndex < 0 || roomIndex >= _rooms.Count || position < 0 || position >= Plate.LENGTH)
        {
            return false;
        }

        Room room = _rooms[roomIndex];
        if (room.IsFirstCharLocked && position == 0)
        {
            return false;
        }

        bool isDigit = digit >= '0' && digit <= '9';
        if (!isDigit && digit != room.InitialPlate.GetChar(position))
        {
            return false;
        }

        Plate plate = room.CurrentPlate.WithChar(position, digit);
        if (plate.Equals(room.CurrentPlate) || !IsInOrder(roomIndex, plate))
        {
            return false;
        }

        int nextUsed = ScrewsUsed - room.ChangeCount + plate.CountDifferences(room.InitialPlate);
        return nextUsed <= Night.Screws + JackpotCount;
    }

    public bool IsInOrder(int roomIndex, int position, char digit)
    {
        if (roomIndex < 0 || roomIndex >= _rooms.Count || position < 0 || position >= Plate.LENGTH)
        {
            return false;
        }

        return IsInOrder(roomIndex, _rooms[roomIndex].CurrentPlate.WithChar(position, digit));
    }

    public bool TrySetDigit(int roomIndex, int position, char digit)
    {
        if (!CanSetDigit(roomIndex, position, digit))
        {
            return false;
        }

        Room room = _rooms[roomIndex];
        room.SetPlate(room.CurrentPlate.WithChar(position, digit));
        return true;
    }

    public bool TryCheckIn(int roomIndex)
    {
        if (IsAllCheckedIn || roomIndex < 0 || roomIndex >= _rooms.Count || IsOccupied(roomIndex))
        {
            return false;
        }

        int guestIndex = _checkedInCount;
        _guestRooms[guestIndex] = roomIndex;
        _checkedInCount++;

        int score = GuestScorer.Score(Night.Guests[guestIndex], _rooms[roomIndex].CurrentPlate);
        if (GuestScorer.GetResult(score) == EStayResult.Jackpot)
        {
            JackpotCount++;
        }

        return true;
    }

    // Door numbers on one floor must rise from left to right.
    private bool IsInOrder(int roomIndex, Plate plate)
    {
        Room room = _rooms[roomIndex];
        for (int i = 0; i < _rooms.Count; i++)
        {
            Room other = _rooms[i];
            if (i == roomIndex || other.Floor != room.Floor)
            {
                continue;
            }

            int otherDoor = other.CurrentPlate.DoorNumber;
            if (other.Door < room.Door && otherDoor >= plate.DoorNumber)
            {
                return false;
            }

            if (other.Door > room.Door && otherDoor <= plate.DoorNumber)
            {
                return false;
            }
        }

        return true;
    }

    public void AddStrike()
    {
        Strikes++;
    }

    public void ResetNight()
    {
        foreach (Room room in _rooms)
        {
            room.SetPlate(room.InitialPlate);
        }

        for (int i = 0; i < _guestRooms.Count; i++)
        {
            _guestRooms[i] = UNASSIGNED;
        }

        _checkedInCount = 0;
        Strikes = 0;
        JackpotCount = 0;
    }
}
