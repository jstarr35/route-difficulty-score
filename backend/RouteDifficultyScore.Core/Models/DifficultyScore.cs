namespace RouteDifficultyScore.Core.Models;

public class DifficultyScore
{
    public int Id { get; set; }
    public int? ActivityId { get; set; }
    public int? RouteId { get; set; }
    public double Score { get; set; }
    public double ElevationScore { get; set; }
    public double GradeScore { get; set; }
    public double WeatherScore { get; set; }
    public double SurfaceScore { get; set; }
    public double EffortDeviationScore { get; set; }
    public double PercentileVsHistory { get; set; }
    public string Classification { get; set; } = string.Empty;
    public Activity? Activity { get; set; }
}
