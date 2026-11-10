using UnityEditor;

public static class DebugNightMenu
{
    private const string ROOT = "FloorF/Debug/";
    private const int LAST_NIGHT_BELIEF = 9;
    private const int ENDING_BELIEF = 12;

    [MenuItem(ROOT + "Go to Night 1", false, 1)]
    private static void GoToNight1() => GoToNight(0);

    [MenuItem(ROOT + "Go to Night 4 (F opens)", false, 4)]
    private static void GoToNight4() => GoToNight(3);

    [MenuItem(ROOT + "Go to Night 5", false, 5)]
    private static void GoToNight5() => GoToNight(4);

    [MenuItem(ROOT + "Go to Night 6", false, 6)]
    private static void GoToNight6() => GoToNight(5);

    [MenuItem(ROOT + "Go to Night 7 (last)", false, 7)]
    private static void GoToNight7() => GoToNight(6);

    [MenuItem(ROOT + "Play Ending", false, 20)]
    private static void PlayEnding()
    {
        GameFlow.Instance.DebugJumpToEnding(ENDING_BELIEF);
    }

    [MenuItem(ROOT + "Go to Night 1", true)]
    [MenuItem(ROOT + "Go to Night 4 (F opens)", true)]
    [MenuItem(ROOT + "Go to Night 5", true)]
    [MenuItem(ROOT + "Go to Night 6", true)]
    [MenuItem(ROOT + "Go to Night 7 (last)", true)]
    [MenuItem(ROOT + "Play Ending", true)]
    private static bool CanJump()
    {
        return EditorApplication.isPlaying && GameFlow.HasInstance;
    }

    private static void GoToNight(int index)
    {
        int belief = index >= 6 ? LAST_NIGHT_BELIEF : index >= 3 ? 3 : 0;
        GameFlow.Instance.DebugJumpToNight(index, belief);
    }
}
