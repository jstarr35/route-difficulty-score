namespace RouteDifficultyScore.Core.DTOs;

public class RouteAnalysisRequestDto
{
    public double DistanceMeters { get; set; }
    public double ElevationGainMeters { get; set; }
    public List<double> ElevationProfile { get; set; } = new();
    public List<double> DistanceProfile { get; set; } = new();
    public string? SurfaceType { get; set; }
    public int UserId { get; set; }
}
