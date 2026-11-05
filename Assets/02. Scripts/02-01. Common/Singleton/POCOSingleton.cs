public abstract class POCOSingleton<T> where T : class, new()
{
    private static T _instance;

    public static bool HasInstance => _instance is not null;

    public static T Instance
    {
        get
        {
            if (_instance is null)
            {
                _instance = new T();
            }

            return _instance;
        }
    }
}
