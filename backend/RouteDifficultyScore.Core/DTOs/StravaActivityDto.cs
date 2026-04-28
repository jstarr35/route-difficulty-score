namespace RouteDifficultyScore.Core.DTOs;
using System.Text.Json.Serialization;

public class StravaActivityDto
{
    [JsonPropertyName("id")]
    public long Id { get; set; }
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("distance")]
    public double Distance { get; set; }
    [JsonPropertyName("total_elevation_gain")]
    public double TotalElevationGain { get; set; }
    [JsonPropertyName("moving_time")]
    public int MovingTime { get; set; }
    [JsonPropertyName("average_speed")]
    public double AverageSpeed { get; set; }
    [JsonPropertyName("average_watts")]
    public double? AverageWatts { get; set; }
    [JsonPropertyName("average_heartrate")]
    public double? AverageHeartrate { get; set; }
    [JsonPropertyName("start_date")]
    public DateTime StartDate { get; set; }
}
