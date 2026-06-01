namespace CommonUtils;

public class Utils
{
    public string FormatDate()
    {
        return DateTime.Now.ToString("yyyy-MM-dd");
    }

    public string Log(string message)
    {
        return $"Log: {message}";
    }
}