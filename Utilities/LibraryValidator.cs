namespace IPG203_LibrarySystem.Utilities;

public static class LibraryValidator
{
    public static bool IsValidId(int id)
    {
        return id > 0;
    }

    public static bool IsValidText(string value)
    {
        return !string.IsNullOrWhiteSpace(value);
    }

    public static bool IsValidDelayedDays(int delayedDays)
    {
        return delayedDays >= 0;
    }
}
