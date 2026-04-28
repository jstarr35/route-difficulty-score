namespace RouteDifficultyScore.Core.Models;

public class Activity
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public long StravaActivityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double DistanceMeters { get; set; }
    public double ElevationGainMeters { get; set; }
    public int MovingTimeSeconds { get; set; }
    public double AverageSpeed { get; set; }
    public double? AverageWatts { get; set; }
    public double? AverageHeartRate { get; set; }
    public DateTime StartDate { get; set; }
    public User User { get; set; } = null!;
    public ICollection<ActivityStream> Streams { get; set; } = new List<ActivityStream>();
    public RouteMetrics? RouteMetrics { get; set; }
    public WeatherSnapshot? WeatherSnapshot { get; set; }
    public DifficultyScore? DifficultyScore { get; set; }
}
