namespace RouteDifficultyScore.Core.Models;

public class User
{
    public int Id { get; set; }
    public string StravaAthleteId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public DateTime TokenExpiry { get; set; }
    public ICollection<Activity> Activities { get; set; } = new List<Activity>();
    public ICollection<UserBaseline> Baselines { get; set; } = new List<UserBaseline>();
}
