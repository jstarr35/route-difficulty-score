using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.Infrastructure.Services;

public class ActivityIngestionService : IActivityIngestionService
{
    private readonly AppDbContext _db;
    private readonly IStravaService _stravaService;
    private readonly IRouteAnalysisService _routeAnalysis;

    public ActivityIngestionService(AppDbContext db, IStravaService stravaService, IRouteAnalysisService routeAnalysis)
    {
        _db = db;
        _stravaService = stravaService;
        _routeAnalysis = routeAnalysis;
    }

    public async Task SyncActivitiesAsync(int userId)
    {
        var user = await _db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException($"User {userId} not found");

        if (user.TokenExpiry <= DateTime.UtcNow)
        {
            var token = await _stravaService.RefreshTokenAsync(user.RefreshToken);
            user.AccessToken = token.AccessToken;
            user.RefreshToken = token.RefreshToken;
            user.TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(token.ExpiresAt).UtcDateTime;
            await _db.SaveChangesAsync();
        }

        var stravaActivities = await _stravaService.GetActivitiesAsync(user.AccessToken);

        foreach (var sa in stravaActivities)
        {
            var existing = await _db.Activities.FirstOrDefaultAsync(a => a.StravaActivityId == sa.Id && a.UserId == userId);
            if (existing != null) continue;

            var activity = new Activity
            {
                UserId = userId,
                StravaActivityId = sa.Id,
                Name = sa.Name,
                DistanceMeters = sa.Distance,
                ElevationGainMeters = sa.TotalElevationGain,
                MovingTimeSeconds = sa.MovingTime,
                AverageSpeed = sa.AverageSpeed,
                AverageWatts = sa.AverageWatts,
                AverageHeartRate = sa.AverageHeartrate,
                StartDate = sa.StartDate
            };
            _db.Activities.Add(activity);
            await _db.SaveChangesAsync();

            try
            {
                var streams = await _stravaService.GetActivityStreamsAsync(user.AccessToken, sa.Id);
                if (streams.Altitude?.Data.Count > 0)
                {
                    _db.ActivityStreams.Add(new ActivityStream
                    {
                        ActivityId = activity.Id,
                        StreamType = "altitude",
                        Data = JsonSerializer.Serialize(streams.Altitude.Data)
                    });
                }
                if (streams.Distance?.Data.Count > 0)
                {
                    _db.ActivityStreams.Add(new ActivityStream
                    {
                        ActivityId = activity.Id,
                        StreamType = "distance",
                        Data = JsonSerializer.Serialize(streams.Distance.Data)
                    });
                }
                await _db.SaveChangesAsync();
            }
            catch { /* Streams may not be available for all activities */ }
        }
    }

    public async Task ProcessActivityMetricsAsync(int activityId)
    {
        await _routeAnalysis.AnalyzeRouteAsync(activityId);
    }
}
