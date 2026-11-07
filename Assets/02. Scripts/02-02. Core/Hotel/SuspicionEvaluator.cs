using System.Collections.Generic;

public static class SuspicionEvaluator
{
    private const int FLOOR_POINTS = 1;
    private const int ORDER_POINTS = 1;
    private const int DUPLICATE_POINTS = 2;
    private const int AUDITOR_MULTIPLIER = 2;

    public static SuspicionReport Evaluate(HotelState state)
    {
        List<SuspicionViolation> violations = new List<SuspicionViolation>();
        HashSet<int> auditedFloors = FindAuditedFloors(state);
        HashSet<Plate> seenPlates = new HashSet<Plate>();
        IReadOnlyList<Room> rooms = state.Rooms;

        for (int i = 0; i < rooms.Count; i++)
        {
            Room room = rooms[i];
            int multiplier = auditedFloors.Contains(room.Floor) ? AUDITOR_MULTIPLIER : 1;

            if (!IsFloorCharValid(room))
            {
                violations.Add(new SuspicionViolation(i, EViolationType.FloorMismatch, FLOOR_POINTS * multiplier));
            }

            bool hasRightRoom = i + 1 < rooms.Count && rooms[i + 1].Floor == room.Floor;
            if (hasRightRoom && room.CurrentPlate.DoorNumber >= rooms[i + 1].CurrentPlate.DoorNumber)
            {
                violations.Add(new SuspicionViolation(i, EViolationType.OrderViolation, ORDER_POINTS * multiplier));
            }

            if (!seenPlates.Add(room.CurrentPlate))
            {
                violations.Add(new SuspicionViolation(i, EViolationType.DuplicateNumber, DUPLICATE_POINTS));
            }
        }

        return new SuspicionReport(violations);
    }

    private static bool IsFloorCharValid(Room room)
    {
        char first = room.CurrentPlate.GetChar(0);
        if (room.IsFourthFloor && first == Plate.FLOOR_F)
        {
            return true;
        }

        return first == (char)('0' + room.Floor);
    }

    private static HashSet<int> FindAuditedFloors(HotelState state)
    {
        HashSet<int> floors = new HashSet<int>();
        for (int i = 0; i < state.GuestRooms.Count; i++)
        {
            int roomIndex = state.GuestRooms[i];
            if (roomIndex != HotelState.UNASSIGNED && state.Night.Guests[i].GuestType == EGuestType.Auditor)
            {
                floors.Add(state.Rooms[roomIndex].Floor);
            }
        }

        return floors;
    }
}
