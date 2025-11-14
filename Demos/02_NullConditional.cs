public class SessionData
{
    public DateTime LastAccess { get; set; }
}

public class User
{
    public SessionData? Data { get; set; }
}

public class Updates
{
    public void UpdateAccess(User? user)
    {
        // Sólo asigna si user no es null y Data no es null
        user?.Data?.LastAccess = DateTime.UtcNow;
    }

    public int GetSquareAssignAndReturnLast(List<int>? numbers, int value)
    {
        numbers?[^1] = value * value;  // sólo realizará si numbers no es null
        return numbers?[^1] ?? -1;
    }
}
