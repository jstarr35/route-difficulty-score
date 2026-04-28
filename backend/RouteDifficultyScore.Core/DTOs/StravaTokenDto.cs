namespace RouteDifficultyScore.Core.DTOs;

public class StravaTokenDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public long ExpiresAt { get; set; }
    public StravaAthleteDto Athlete { get; set; } = new();
}

public class StravaAthleteDto
{
    public long Id { get; set; }
    public string Firstname { get; set; } = string.Empty;
    public string Lastname { get; set; } = string.Empty;
}
