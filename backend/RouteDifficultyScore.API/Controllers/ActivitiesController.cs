using Hangfire;
using Hangfire.Storage;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.DTOs;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.API.Controllers;

[ApiController]
[Route("api/activities")]
public class ActivitiesController(
    AppDbContext db,
    IBackgroundJobClient backgroundJobs,
    JobStorage jobStorage) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityDto>>> GetActivities([FromQuery] int userId)
    {
        var activities = await db.Activities
            .Include(a => a.DifficultyScore)
            .Where(a => a.UserId == userId)
            .OrderByDescending(a => a.StartDate)
            .ToListAsync();

        var dtos = activities.Select(a => new ActivityDto
        {
            Id = a.Id,
            StravaActivityId = a.StravaActivityId,
            Name = a.Name,
            DistanceMeters = a.DistanceMeters,
            ElevationGainMeters = a.ElevationGainMeters,
            MovingTimeSeconds = a.MovingTimeSeconds,
            AverageSpeed = a.AverageSpeed,
            StartDate = a.StartDate,
            DifficultyScore = a.DifficultyScore == null ? null : new DifficultyScoreDto
            {
                Id = a.DifficultyScore.Id,
                ActivityId = a.DifficultyScore.ActivityId,
                Score = a.DifficultyScore.Score,
                ElevationScore = a.DifficultyScore.ElevationScore,
                GradeScore = a.DifficultyScore.GradeScore,
                WeatherScore = a.DifficultyScore.WeatherScore,
                SurfaceScore = a.DifficultyScore.SurfaceScore,
                EffortDeviationScore = a.DifficultyScore.EffortDeviationScore,
                PercentileVsHistory = a.DifficultyScore.PercentileVsHistory,
                Classification = a.DifficultyScore.Classification,
                ComparisonMessage = $"This route is harder than {a.DifficultyScore.PercentileVsHistory}% of your activities"
            }
        });
        return Ok(dtos);
    }

    [HttpPost("sync")]
    public async Task<IActionResult> SyncActivities([FromQuery] int userId)
    {
        var userExists = await db.Users.AnyAsync(u => u.Id == userId);
        if (!userExists)
            return NotFound(new { error = $"User {userId} not found" });

        var jobId = backgroundJobs.Enqueue<IActivityIngestionService>(service => service.SyncActivitiesAsync(userId));
        return Accepted(new { message = "Activity sync queued", jobId });
    }

    [HttpGet("sync/{jobId}")]
    public IActionResult GetSyncJobStatus(string jobId)
    {
        var details = jobStorage.GetMonitoringApi().JobDetails(jobId);
        if (details == null)
            return NotFound(new { error = $"Job {jobId} not found" });

        var latestState = details.History
            .OrderByDescending(state => state.CreatedAt)
            .FirstOrDefault();

        return Ok(new
        {
            jobId,
            state = latestState?.StateName ?? "Unknown",
            reason = latestState?.Reason,
            createdAt = details.CreatedAt,
            expiresAt = details.ExpireAt,
            method = details.Job?.Method.Name
        });
    }
}
