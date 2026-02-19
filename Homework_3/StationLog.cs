namespace homework3;

public class StationLog
{
    public void Write(string message)
    {
        using var writer = new StreamWriter("station_log.txt", append: true);
        writer.WriteLine($"{DateTime.Now}: {message}");
    }
}