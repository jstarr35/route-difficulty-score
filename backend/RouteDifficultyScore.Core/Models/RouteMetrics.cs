namespace RouteDifficultyScore.Core.Models;

public class RouteMetrics
{
    public int Id { get; set; }
    public int? ActivityId { get; set; }
    public double DistanceMeters { get; set; }
    public double ElevationGainMeters { get; set; }
    public double ElevationPerMile { get; set; }
    public double AvgGrade { get; set; }
    public double MaxGrade { get; set; }
    public string GradeDistributionJson { get; set; } = string.Empty;
    public string? SurfaceType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Activity? Activity { get; set; }
}
