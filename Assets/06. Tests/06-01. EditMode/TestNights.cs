using System.Collections.Generic;
using System.IO;

public static class TestNights
{
    private const string DATA_PATH = "Assets/03. Data/nights.json";

    public static List<NightDef> LoadAll()
    {
        return NightDataLoader.Parse(File.ReadAllText(DATA_PATH)).Nights;
    }

    public static GuestDef Believer(int lucky, int fear)
    {
        return new GuestDef { Type = "believer", Lucky = lucky, Fear = fear };
    }

    public static GuestDef Sleeper(int lucky, int fear)
    {
        return new GuestDef { Type = "sleeper", Lucky = lucky, Fear = fear };
    }

    public static GuestDef Guest(string type)
    {
        return new GuestDef { Type = type };
    }

    public static NightDef Night(List<int> floors, int screws, params GuestDef[] guests)
    {
        return new NightDef { Floors = floors, Screws = screws, Guests = new List<GuestDef>(guests) };
    }
}
