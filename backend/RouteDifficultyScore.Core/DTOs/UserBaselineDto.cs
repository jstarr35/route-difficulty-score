namespace RouteDifficultyScore.Core.DTOs;

public class UserBaselineDto
{
    public int UserId { get; set; }
    public List<BaselineClusterDto> Clusters { get; set; } = new();
}

public class BaselineClusterDto
{
    public int TerrainClusterId { get; set; }
    public double AvgPace { get; set; }
    public double AvgPower { get; set; }
    public double StdDev { get; set; }
    public int SampleSize { get; set; }
}
