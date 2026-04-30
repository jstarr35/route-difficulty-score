using Microsoft.Extensions.Logging;
using RouteDifficultyScore.Core.DTOs;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace RouteDifficultyScore.Infrastructure
{
    public class StravaApiClient(HttpClient httpClient, ILogger<StravaApiClient> logger)
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public async Task<List<StravaActivityDto>> GetActivitiesAsync(string accessToken, int page, int perPage)
        {
            var request = new HttpRequestMessage(HttpMethod.Get,
                $"api/v3/athlete/activities?page={page}&per_page={perPage}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                logger.LogError("Strava activities request failed: {StatusCode} {Body}", response.StatusCode, body);
                response.EnsureSuccessStatusCode();
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<StravaActivityDto>>(json, JsonOptions) ?? new List<StravaActivityDto>();
        }

        public async Task<StravaTokenResponseDto> ExchangeCodeAsync(string clientId, string clientSecret, string code)
        {
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["code"] = code,
                ["grant_type"] = "authorization_code"
            });

            var response = await httpClient.PostAsync("oauth/token", content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                logger.LogError("Strava token exchange failed: {StatusCode} {Body}", response.StatusCode, body);
                response.EnsureSuccessStatusCode();
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<StravaTokenResponseDto>(json, JsonOptions)
                   ?? throw new InvalidOperationException("Failed to deserialize token response");
        }

        public async Task<StravaTokenResponseDto> RefreshTokenAsync(string clientId, string clientSecret, string refreshToken)
        {
            var content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["client_id"] = clientId,
                ["client_secret"] = clientSecret,
                ["refresh_token"] = refreshToken,
                ["grant_type"] = "refresh_token"
            });

            var response = await httpClient.PostAsync("oauth/token", content);

            if (!response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync();
                logger.LogError("Strava token refresh failed: {StatusCode} {Body}", response.StatusCode, body);
                response.EnsureSuccessStatusCode();
            }

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<StravaTokenResponseDto>(json, JsonOptions)
                   ?? throw new InvalidOperationException("Failed to deserialize token response");
        }
    }
}
