namespace RouteDifficultyScore.Core.Models;

public class ActivityStream
{
    public int Id { get; set; }
    public int ActivityId { get; set; }
    public string StreamType { get; set; } = string.Empty;
    public string Data { get; set; } = string.Empty;
    public Activity Activity { get; set; } = null!;
}
