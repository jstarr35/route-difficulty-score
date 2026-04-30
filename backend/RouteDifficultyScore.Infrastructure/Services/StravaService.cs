using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RouteDifficultyScore.Core.DTOs;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;
using System.Net.Http.Json;

namespace RouteDifficultyScore.Infrastructure.Services;

public class StravaService(HttpClient httpClient, StravaApiClient stravaClient, AppDbContext db, IConfiguration configuration, ILogger<IStravaService> logger) : IStravaService
{
    private readonly string _clientId = configuration["Strava:ClientId"] ?? string.Empty;
    private readonly string _clientSecret = configuration["Strava:ClientSecret"] ?? string.Empty;
    private readonly string _redirectUri = configuration["Strava:RedirectUri"] ?? string.Empty;

    public string GetAuthorizationUrl(string redirectUri)
    {
        var scope = "read,activity:read_all";
        return $"https://www.strava.com/oauth/authorize?client_id={_clientId}&redirect_uri={Uri.EscapeDataString(redirectUri)}&response_type=code&scope={scope}";
    }

    public async Task<User> HandleCallbackAsync(string code)
    {
        var tokenResponse = await stravaClient.ExchangeCodeAsync(_clientId, _clientSecret, code);

        var athlete = await db.Users.FirstOrDefaultAsync(a => a.StravaAthleteId == tokenResponse.AthleteId.ToString());
        var now = DateTime.UtcNow;

        if (athlete is null)
        {
            athlete = new User
            {
                StravaAthleteId = tokenResponse.AthleteId.ToString(),
                AccessToken = tokenResponse.AccessToken,
                RefreshToken = tokenResponse.RefreshToken,
                TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenResponse.ExpiresAt).UtcDateTime
              
            };
            db.Users.Add(athlete);
        }
        else
        {
            athlete.AccessToken = tokenResponse.AccessToken;
            athlete.RefreshToken = tokenResponse.RefreshToken;
            athlete.TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenResponse.ExpiresAt).UtcDateTime;
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Stored tokens for Strava athlete {AthleteId}", tokenResponse.AthleteId);
        return athlete;
    }

    public async Task<string> GetValidAccessTokenAsync(long stravaAthleteId)
    {
        var athlete = await db.Users.FirstOrDefaultAsync(a => a.StravaAthleteId == stravaAthleteId.ToString())
                      ?? throw new InvalidOperationException($"Athlete {stravaAthleteId} not found");

        if (DateTime.UtcNow < athlete.TokenExpiry.AddMinutes(-5))
            return athlete.AccessToken;

        logger.LogInformation("Refreshing access token for athlete {AthleteId}", stravaAthleteId);

        var clientId = _clientId ?? throw new InvalidOperationException("Strava ClientId not configured");
        var clientSecret = _clientSecret ?? throw new InvalidOperationException("Strava ClientSecret not configured");

        var tokenResponse = await stravaClient.RefreshTokenAsync(clientId, clientSecret, athlete.RefreshToken);

        athlete.AccessToken = tokenResponse.AccessToken;
        athlete.RefreshToken = tokenResponse.RefreshToken;
        athlete.TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenResponse.ExpiresAt).UtcDateTime;

        await db.SaveChangesAsync();
        return athlete.AccessToken;
    }

    //public string GetAuthorizationUrl(string state)
    //{
    //    return $"https://www.strava.com/oauth/authorize?client_id={_clientId}&redirect_uri={Uri.EscapeDataString(_redirectUri)}&response_type=code&approval_prompt=auto&scope=read,activity:read_all&state={state}";
    //}

    public async Task<StravaTokenDto> ExchangeCodeForTokenAsync(string code)
    {
        var response = await httpClient.PostAsync("https://www.strava.com/oauth/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _clientId,
            ["client_secret"] = _clientSecret,
            ["code"] = code,
            ["grant_type"] = "authorization_code"
        }));
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            logger.LogError("Strava code exchange failed: {StatusCode} {Body}", response.StatusCode, errorBody);
            response.EnsureSuccessStatusCode();
        }
        return await response.Content.ReadFromJsonAsync<StravaTokenDto>() ?? throw new InvalidOperationException("Failed to parse token response");
    }

    public async Task<StravaTokenDto> RefreshTokenAsync(string refreshToken)
    {
        var response = await httpClient.PostAsync("https://www.strava.com/oauth/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _clientId,
            ["client_secret"] = _clientSecret,
            ["refresh_token"] = refreshToken,
            ["grant_type"] = "refresh_token"
        }));
        if (!response.IsSuccessStatusCode)
        {
            var errorBody = await response.Content.ReadAsStringAsync();
            logger.LogError("Strava token refresh failed: {StatusCode} {Body}", response.StatusCode, errorBody);
            response.EnsureSuccessStatusCode();
        }
        return await response.Content.ReadFromJsonAsync<StravaTokenDto>() ?? throw new InvalidOperationException("Failed to parse refresh token response");
    }

    public async Task<IEnumerable<StravaActivityDto>> GetActivitiesAsync(string accessToken, int page = 1, int perPage = 30)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://www.strava.com/api/v3/athlete/activities?page={page}&per_page={perPage}");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<StravaActivityDto>>() ?? new();
    }

    public async Task<StravaStreamDto> GetActivityStreamsAsync(string accessToken, long activityId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://www.strava.com/api/v3/activities/{activityId}/streams?keys=latlng,altitude,distance,grade_smooth&key_by_type=true");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        var response = await httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StravaStreamDto>() ?? new();
    }
}
