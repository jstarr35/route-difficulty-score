namespace RouteDifficultyScore.Core.Models;

public class WeatherSnapshot
{
    public int Id { get; set; }
    public int ActivityId { get; set; }
    public double WindSpeed { get; set; }
    public double WindDirection { get; set; }
    public double Temperature { get; set; }
    public double Humidity { get; set; }
    public Activity Activity { get; set; } = null!;
}
