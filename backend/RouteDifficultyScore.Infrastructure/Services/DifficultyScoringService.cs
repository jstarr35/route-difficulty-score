using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.Infrastructure.Services;

public class DifficultyScoringService : IDifficultyScoringService
{
    private readonly AppDbContext _db;
    private readonly IUserBaselineService _baselineService;

    public DifficultyScoringService(AppDbContext db, IUserBaselineService baselineService)
    {
        _db = db;
        _baselineService = baselineService;
    }

    public async Task<DifficultyScore> ComputeScoreAsync(int activityId)
    {
        var activity = await _db.Activities
            .Include(a => a.RouteMetrics)
            .Include(a => a.WeatherSnapshot)
            .Include(a => a.DifficultyScore)
            .FirstOrDefaultAsync(a => a.Id == activityId)
            ?? throw new InvalidOperationException($"Activity {activityId} not found");

        if (activity.RouteMetrics == null)
            throw new InvalidOperationException($"Route metrics not computed for activity {activityId}");

        return await ComputeScoreInternalAsync(activity.RouteMetrics, activity.UserId, activityId, activity.WeatherSnapshot);
    }

    public async Task<DifficultyScore> ComputeScoreForRouteAsync(RouteMetrics routeMetrics, int userId)
    {
        return await ComputeScoreInternalAsync(routeMetrics, userId, null, null);
    }

    private async Task<DifficultyScore> ComputeScoreInternalAsync(RouteMetrics routeMetrics, int userId, int? activityId, WeatherSnapshot? weather)
    {
        var allMetrics = await _db.RouteMetrics
            .Where(r => r.ActivityId.HasValue && _db.Activities.Any(a => a.Id == r.ActivityId && a.UserId == userId))
            .ToListAsync();

        double userAvgElevPerMile = allMetrics.Count > 0 ? allMetrics.Average(m => m.ElevationPerMile) : 100;

        double elevScore = ComputeElevationScore(routeMetrics.ElevationPerMile, userAvgElevPerMile);
        var gradeDistribution = JsonSerializer.Deserialize<GradeDistribution>(routeMetrics.GradeDistributionJson) ?? new();
        double gradeScore = ComputeGradeScore(gradeDistribution);
        double surfaceScore = ComputeSurfaceScore(routeMetrics.SurfaceType);
        double weatherScore = ComputeWeatherScore(weather);

        double predictedEffort = await _baselineService.PredictEffortAsync(userId, routeMetrics);
        int clusterIdForBaseline = _baselineService.DetermineTerrainCluster(routeMetrics.ElevationPerMile, gradeDistribution);
        var baseline = await _baselineService.GetBaselineAsync(userId, clusterIdForBaseline);
        double baselineEffort = baseline?.AvgPace ?? predictedEffort;
        double effortDeviationScore = ComputeEffortDeviationScore(predictedEffort, baselineEffort);

        double rawScore = (elevScore * 0.25) + (gradeScore * 0.25) + (surfaceScore * 0.10) + (weatherScore * 0.15) + (effortDeviationScore * 0.25);
        double normalizedScore = Math.Max(0, rawScore * 100);

        double percentile = await ComputePercentileAsync(userId, normalizedScore);

        var score = new DifficultyScore
        {
            ActivityId = activityId,
            Score = Math.Round(normalizedScore, 2),
            ElevationScore = Math.Round(elevScore, 4),
            GradeScore = Math.Round(gradeScore, 4),
            WeatherScore = Math.Round(weatherScore, 4),
            SurfaceScore = Math.Round(surfaceScore, 4),
            EffortDeviationScore = Math.Round(effortDeviationScore, 4),
            PercentileVsHistory = Math.Round(percentile, 2),
            Classification = ClassifyScore(normalizedScore)
        };

        if (activityId.HasValue)
        {
            var existing = await _db.DifficultyScores.FirstOrDefaultAsync(s => s.ActivityId == activityId);
            if (existing != null)
            {
                existing.Score = score.Score;
                existing.ElevationScore = score.ElevationScore;
                existing.GradeScore = score.GradeScore;
                existing.WeatherScore = score.WeatherScore;
                existing.SurfaceScore = score.SurfaceScore;
                existing.EffortDeviationScore = score.EffortDeviationScore;
                existing.PercentileVsHistory = score.PercentileVsHistory;
                existing.Classification = score.Classification;
                _db.DifficultyScores.Update(existing);
                await _db.SaveChangesAsync();
                return existing;
            }
            _db.DifficultyScores.Add(score);
            await _db.SaveChangesAsync();
        }

        return score;
    }

    public double ComputeElevationScore(double elevationPerMile, double userAvgElevationPerMile)
    {
        if (userAvgElevationPerMile <= 0) return 0.5;
        return elevationPerMile / userAvgElevationPerMile;
    }

    public double ComputeGradeScore(GradeDistribution gradeDistribution)
    {
        return (gradeDistribution.Grade3To6 * 1.0) +
               (gradeDistribution.Grade6To9 * 2.0) +
               (gradeDistribution.Grade9Plus * 3.0);
    }

    public double ComputeSurfaceScore(string? surfaceType)
    {
        return surfaceType?.ToLower() switch
        {
            "gravel" => 1.2,
            "trail" => 1.35,
            _ => 1.0
        };
    }

    public double ComputeWeatherScore(WeatherSnapshot? weatherSnapshot)
    {
        if (weatherSnapshot == null) return 1.0;
        double score = 1.0;
        if (weatherSnapshot.WindSpeed > 20) score += 0.2;
        else if (weatherSnapshot.WindSpeed > 10) score += 0.1;
        if (weatherSnapshot.Temperature > 30) score += 0.15;
        else if (weatherSnapshot.Temperature > 25) score += 0.05;
        return score;
    }

    public double ComputeEffortDeviationScore(double predictedEffort, double baselineEffort)
    {
        if (baselineEffort <= 0) return 0;
        return (predictedEffort - baselineEffort) / baselineEffort;
    }

    public string ClassifyScore(double score)
    {
        if (score < 40) return "Easy";
        if (score < 60) return "Moderate";
        if (score < 80) return "Hard";
        return "Very Hard";
    }

    public double ComputePercentile(int userId, double score)
    {
        return ComputePercentileAsync(userId, score).GetAwaiter().GetResult();
    }

    private async Task<double> ComputePercentileAsync(int userId, double score)
    {
        var scores = await _db.DifficultyScores
            .Where(s => s.ActivityId.HasValue && _db.Activities.Any(a => a.Id == s.ActivityId && a.UserId == userId))
            .Select(s => s.Score)
            .ToListAsync();

        if (scores.Count == 0) return 50.0;
        double lower = scores.Count(s => s < score);
        return Math.Round(lower / scores.Count * 100, 1);
    }
}
