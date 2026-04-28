namespace RouteDifficultyScore.Core.DTOs;
using System.Text.Json.Serialization;

public class StravaStreamDto
{
    [JsonPropertyName("latlng")]
    public StravaStreamDataDto<double[]>? LatLng { get; set; }
    [JsonPropertyName("altitude")]
    public StravaStreamDataDto<double>? Altitude { get; set; }
    [JsonPropertyName("distance")]
    public StravaStreamDataDto<double>? Distance { get; set; }
    [JsonPropertyName("grade_smooth")]
    public StravaStreamDataDto<double>? GradeSmooth { get; set; }
}

public class StravaStreamDataDto<T>
{
    [JsonPropertyName("data")]
    public List<T> Data { get; set; } = new();
    [JsonPropertyName("series_type")]
    public string SeriesType { get; set; } = string.Empty;
}
