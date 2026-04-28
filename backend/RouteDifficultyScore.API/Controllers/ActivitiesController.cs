using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.DTOs;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.API.Controllers;

[ApiController]
[Route("api/activities")]
public class ActivitiesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IActivityIngestionService _ingestionService;

    public ActivitiesController(AppDbContext db, IActivityIngestionService ingestionService)
    {
        _db = db;
        _ingestionService = ingestionService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ActivityDto>>> GetActivities([FromQuery] int userId)
    {
        var activities = await _db.Activities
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
        await _ingestionService.SyncActivitiesAsync(userId);
        return Ok(new { message = "Activities synchronized successfully" });
    }
}
