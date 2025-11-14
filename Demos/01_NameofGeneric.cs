public class GenericLogger
{
    public static void LogTypeName<T>()
    {
        Console.WriteLine($"Logging type: {nameof(T)}");
    }

    public static void LogGenericType(Type genericType)
    {
        // Unbound generic type
        Console.WriteLine($"Generic type (unbound): {nameof(List<int>)}");
    }
}

