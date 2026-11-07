using System.Collections.Generic;

public class HotelState
{
    public const int UNASSIGNED = -1;

    private readonly List<Room> _rooms = new List<Room>();
    private readonly List<int> _guestRooms = new List<int>();
    private readonly List<HotelSnapshot> _snapshots = new List<HotelSnapshot>();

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
    public int RemainingScrews => Night.Screws - ScrewsUsed;
    public bool CanUndo => _snapshots.Count > 0;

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

    public bool IsAllAssigned
    {
        get
        {
            foreach (int roomIndex in _guestRooms)
            {
                if (roomIndex == UNASSIGNED)
                {
                    return false;
                }
            }

            return true;
        }
    }

    public bool TrySetDigit(int roomIndex, int position, char digit)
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
        if (plate.Equals(room.CurrentPlate))
        {
            return false;
        }

        int nextUsed = ScrewsUsed - room.ChangeCount + plate.CountDifferences(room.InitialPlate);
        if (nextUsed > Night.Screws)
        {
            return false;
        }

        SaveSnapshot();
        room.SetPlate(plate);
        return true;
    }

    public bool TryAssign(int guestIndex, int roomIndex)
    {
        if (guestIndex < 0 || guestIndex >= _guestRooms.Count || roomIndex < 0 || roomIndex >= _rooms.Count)
        {
            return false;
        }

        int previousRoom = _guestRooms[guestIndex];
        if (previousRoom == roomIndex)
        {
            return false;
        }

        SaveSnapshot();
        int occupant = _guestRooms.IndexOf(roomIndex);
        if (occupant != -1)
        {
            _guestRooms[occupant] = previousRoom;
        }

        _guestRooms[guestIndex] = roomIndex;
        return true;
    }

    public bool TryUnassign(int guestIndex)
    {
        if (guestIndex < 0 || guestIndex >= _guestRooms.Count || _guestRooms[guestIndex] == UNASSIGNED)
        {
            return false;
        }

        SaveSnapshot();
        _guestRooms[guestIndex] = UNASSIGNED;
        return true;
    }

    public bool TryUndo()
    {
        if (_snapshots.Count == 0)
        {
            return false;
        }

        int last = _snapshots.Count - 1;
        HotelSnapshot snapshot = _snapshots[last];
        _snapshots.RemoveAt(last);

        for (int i = 0; i < _rooms.Count; i++)
        {
            _rooms[i].SetPlate(snapshot.Plates[i]);
        }

        for (int i = 0; i < _guestRooms.Count; i++)
        {
            _guestRooms[i] = snapshot.GuestRooms[i];
        }

        return true;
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

        ClearHistory();
    }

    public void ClearHistory()
    {
        _snapshots.Clear();
    }

    private void SaveSnapshot()
    {
        List<Plate> plates = new List<Plate>(_rooms.Count);
        foreach (Room room in _rooms)
        {
            plates.Add(room.CurrentPlate);
        }

        _snapshots.Add(new HotelSnapshot(plates, new List<int>(_guestRooms)));
    }
}
