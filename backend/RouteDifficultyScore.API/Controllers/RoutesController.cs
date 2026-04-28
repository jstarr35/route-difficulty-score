using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.DTOs;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.API.Controllers;

[ApiController]
[Route("api/routes")]
public class RoutesController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IRouteAnalysisService _routeAnalysis;
    private readonly IDifficultyScoringService _scoringService;

    public RoutesController(AppDbContext db, IRouteAnalysisService routeAnalysis, IDifficultyScoringService scoringService)
    {
        _db = db;
        _routeAnalysis = routeAnalysis;
        _scoringService = scoringService;
    }

    [HttpGet("{id}/difficulty")]
    public async Task<ActionResult<DifficultyScoreDto>> GetDifficulty(int id)
    {
        var score = await _db.DifficultyScores.FirstOrDefaultAsync(s => s.ActivityId == id);
        if (score == null) return NotFound();
        return Ok(new DifficultyScoreDto
        {
            Id = score.Id, ActivityId = score.ActivityId, Score = score.Score,
            ElevationScore = score.ElevationScore, GradeScore = score.GradeScore,
            WeatherScore = score.WeatherScore, SurfaceScore = score.SurfaceScore,
            EffortDeviationScore = score.EffortDeviationScore, PercentileVsHistory = score.PercentileVsHistory,
            Classification = score.Classification,
            ComparisonMessage = $"This route is harder than {score.PercentileVsHistory}% of your activities"
        });
    }

    [HttpPost("analyze")]
    public async Task<ActionResult<DifficultyScoreDto>> AnalyzeRoute([FromBody] RouteAnalysisRequestDto request)
    {
        var metrics = _routeAnalysis.ComputeMetrics(request.ElevationProfile, request.DistanceProfile);
        metrics.DistanceMeters = request.DistanceMeters > 0 ? request.DistanceMeters : metrics.DistanceMeters;
        metrics.ElevationGainMeters = request.ElevationGainMeters > 0 ? request.ElevationGainMeters : metrics.ElevationGainMeters;
        metrics.SurfaceType = request.SurfaceType;
        var score = await _scoringService.ComputeScoreForRouteAsync(metrics, request.UserId);
        return Ok(new DifficultyScoreDto
        {
            Score = score.Score, ElevationScore = score.ElevationScore, GradeScore = score.GradeScore,
            WeatherScore = score.WeatherScore, SurfaceScore = score.SurfaceScore,
            EffortDeviationScore = score.EffortDeviationScore, PercentileVsHistory = score.PercentileVsHistory,
            Classification = score.Classification,
            ComparisonMessage = $"This route is harder than {score.PercentileVsHistory}% of your activities"
        });
    }
}
