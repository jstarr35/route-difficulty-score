namespace RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.DTOs;

public interface IStravaService
{
    string GetAuthorizationUrl(string state);
    Task<StravaTokenDto> ExchangeCodeForTokenAsync(string code);
    Task<StravaTokenDto> RefreshTokenAsync(string refreshToken);
    Task<IEnumerable<StravaActivityDto>> GetActivitiesAsync(string accessToken, int page = 1, int perPage = 30);
    Task<StravaStreamDto> GetActivityStreamsAsync(string accessToken, long activityId);
}
