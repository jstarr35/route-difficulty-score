using System.Text.Json;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.Infrastructure.Services;

public class ActivityIngestionService(
    AppDbContext db,
    IStravaService stravaService,
    IRouteAnalysisService routeAnalysis,
    IDifficultyScoringService difficultyScoring,
    IUserBaselineService baselineService,
    IBackgroundJobClient backgroundJobs) : IActivityIngestionService
{
    public async Task SyncActivitiesAsync(int userId)
    {
        var user = await db.Users.FindAsync(userId)
            ?? throw new InvalidOperationException($"User {userId} not found");

        if (user.TokenExpiry <= DateTime.UtcNow)
        {
            if (string.IsNullOrWhiteSpace(user.RefreshToken))
                throw new InvalidOperationException("Missing Strava refresh token. Reconnect your Strava account by visiting /api/auth/strava/login.");

            var token = await stravaService.RefreshTokenAsync(user.RefreshToken);
            user.AccessToken = token.AccessToken;
            user.RefreshToken = token.RefreshToken;
            user.TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(token.ExpiresAt).UtcDateTime;
            await db.SaveChangesAsync();
        }

        var stravaActivities = await stravaService.GetActivitiesAsync(user.AccessToken);
        var activityIdsToAnalyze = new List<int>();

        foreach (var sa in stravaActivities)
        {
            var activity = await db.Activities
                .Include(a => a.RouteMetrics)
                .Include(a => a.DifficultyScore)
                .FirstOrDefaultAsync(a => a.StravaActivityId == sa.Id && a.UserId == userId);

            var isNewActivity = activity == null;

            if (activity == null)
            {
                activity = new Activity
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
                db.Activities.Add(activity);
                await db.SaveChangesAsync();
            }

            if (isNewActivity)
            {
                try
                {
                    var streams = await stravaService.GetActivityStreamsAsync(user.AccessToken, sa.Id);
                    if (streams.Altitude?.Data.Count > 0)
                    {
                        db.ActivityStreams.Add(new ActivityStream
                        {
                            ActivityId = activity.Id,
                            StreamType = "altitude",
                            Data = JsonSerializer.Serialize(streams.Altitude.Data)
                        });
                    }
                    if (streams.Distance?.Data.Count > 0)
                    {
                        db.ActivityStreams.Add(new ActivityStream
                        {
                            ActivityId = activity.Id,
                            StreamType = "distance",
                            Data = JsonSerializer.Serialize(streams.Distance.Data)
                        });
                    }
                    await db.SaveChangesAsync();
                }
                catch { /* Streams may not be available for all activities */ }
            }

            if (isNewActivity || activity.RouteMetrics == null || activity.DifficultyScore == null)
                activityIdsToAnalyze.Add(activity.Id);
        }

        QueueActivityProcessingJobs(userId, activityIdsToAnalyze.Distinct().ToList());
    }

    public async Task ProcessActivityMetricsAsync(int activityId)
    {
        await routeAnalysis.AnalyzeRouteAsync(activityId);
        await difficultyScoring.ComputeScoreAsync(activityId);
    }

    public async Task RecalculateBaselineAndScoresAsync(int userId)
    {
        await baselineService.RecalculateBaselineAsync(userId);

        var scoredActivityIds = await db.Activities
            .Where(a => a.UserId == userId && a.RouteMetrics != null)
            .Select(a => a.Id)
            .ToListAsync();

        foreach (var activityId in scoredActivityIds)
        {
            await difficultyScoring.ComputeScoreAsync(activityId);
        }
    }

    private void QueueActivityProcessingJobs(int userId, IReadOnlyCollection<int> activityIds)
    {
        if (activityIds.Count == 0)
            return;

        string? previousJobId = null;
        foreach (var activityId in activityIds)
        {
            previousJobId = previousJobId == null
                ? backgroundJobs.Enqueue<IActivityIngestionService>(service => service.ProcessActivityMetricsAsync(activityId))
                : backgroundJobs.ContinueJobWith<IActivityIngestionService>(previousJobId, service => service.ProcessActivityMetricsAsync(activityId));
        }

        backgroundJobs.ContinueJobWith<IActivityIngestionService>(
            previousJobId!,
            service => service.RecalculateBaselineAndScoresAsync(userId));
    }
}
