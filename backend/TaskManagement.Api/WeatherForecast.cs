namespace TaskManagement.Api;

public class WeatherForecast
{
    public DateOnly Date { get; set; }

    public int TemperatureC { get; set; }

    public int TemperatureF => (int)Math.Round(32 + TemperatureC * 9.0 / 5.0, MidpointRounding.AwayFromZero);

    public string? Summary { get; set; }
}
