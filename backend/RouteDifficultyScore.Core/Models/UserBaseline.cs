namespace RouteDifficultyScore.Core.Models;

public class UserBaseline
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int TerrainClusterId { get; set; }
    public double AvgPace { get; set; }
    public double AvgPower { get; set; }
    public double StdDev { get; set; }
    public int SampleSize { get; set; }
    public User User { get; set; } = null!;
}
