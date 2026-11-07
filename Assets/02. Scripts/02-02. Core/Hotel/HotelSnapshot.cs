using System.Collections.Generic;

public class HotelSnapshot
{
    public HotelSnapshot(List<Plate> plates, List<int> guestRooms)
    {
        Plates = plates;
        GuestRooms = guestRooms;
    }

    public List<Plate> Plates { get; }
    public List<int> GuestRooms { get; }
}
