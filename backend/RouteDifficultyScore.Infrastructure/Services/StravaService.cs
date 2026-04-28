using System.Net.Http.Json;
using Microsoft.Extensions.Configuration;
using RouteDifficultyScore.Core.DTOs;
using RouteDifficultyScore.Core.Interfaces;

namespace RouteDifficultyScore.Infrastructure.Services;

public class StravaService : IStravaService
{
    private readonly HttpClient _httpClient;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly string _redirectUri;

    public StravaService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _clientId = configuration["Strava:ClientId"] ?? string.Empty;
        _clientSecret = configuration["Strava:ClientSecret"] ?? string.Empty;
        _redirectUri = configuration["Strava:RedirectUri"] ?? string.Empty;
    }

    public string GetAuthorizationUrl(string state)
    {
        return $"https://www.strava.com/oauth/authorize?client_id={_clientId}&redirect_uri={Uri.EscapeDataString(_redirectUri)}&response_type=code&approval_prompt=auto&scope=read,activity:read_all&state={state}";
    }

    public async Task<StravaTokenDto> ExchangeCodeForTokenAsync(string code)
    {
        var response = await _httpClient.PostAsync("https://www.strava.com/oauth/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _clientId,
            ["client_secret"] = _clientSecret,
            ["code"] = code,
            ["grant_type"] = "authorization_code"
        }));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StravaTokenDto>() ?? throw new InvalidOperationException("Failed to parse token response");
    }

    public async Task<StravaTokenDto> RefreshTokenAsync(string refreshToken)
    {
        var response = await _httpClient.PostAsync("https://www.strava.com/oauth/token", new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["client_id"] = _clientId,
            ["client_secret"] = _clientSecret,
            ["refresh_token"] = refreshToken,
            ["grant_type"] = "refresh_token"
        }));
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StravaTokenDto>() ?? throw new InvalidOperationException("Failed to parse refresh token response");
    }

    public async Task<IEnumerable<StravaActivityDto>> GetActivitiesAsync(string accessToken, int page = 1, int perPage = 30)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://www.strava.com/api/v3/athlete/activities?page={page}&per_page={perPage}");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<StravaActivityDto>>() ?? new();
    }

    public async Task<StravaStreamDto> GetActivityStreamsAsync(string accessToken, long activityId)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, $"https://www.strava.com/api/v3/activities/{activityId}/streams?keys=latlng,altitude,distance,grade_smooth&key_by_type=true");
        request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accessToken);
        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<StravaStreamDto>() ?? new();
    }
}
