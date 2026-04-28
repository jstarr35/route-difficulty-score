namespace RouteDifficultyScore.Core.DTOs;

public class ActivityDto
{
    public int Id { get; set; }
    public long StravaActivityId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double DistanceMeters { get; set; }
    public double ElevationGainMeters { get; set; }
    public int MovingTimeSeconds { get; set; }
    public double AverageSpeed { get; set; }
    public DateTime StartDate { get; set; }
    public DifficultyScoreDto? DifficultyScore { get; set; }
}
