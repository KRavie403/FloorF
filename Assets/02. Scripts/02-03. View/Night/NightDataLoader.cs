using UnityEngine;

public static class NightDataLoader
{
    public static NightCollection Parse(string json)
    {
        return JsonUtility.FromJson<NightCollection>(json);
    }
}
