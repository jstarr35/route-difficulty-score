using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.Infrastructure.Services;

public class RouteAnalysisService : IRouteAnalysisService
{
    private readonly AppDbContext _db;
    private readonly IGradeAnalysisService _gradeAnalysis;

    public RouteAnalysisService(AppDbContext db, IGradeAnalysisService gradeAnalysis)
    {
        _db = db;
        _gradeAnalysis = gradeAnalysis;
    }

    public async Task<RouteMetrics> AnalyzeRouteAsync(int activityId)
    {
        var activity = await _db.Activities
            .Include(a => a.Streams)
            .FirstOrDefaultAsync(a => a.Id == activityId)
            ?? throw new InvalidOperationException($"Activity {activityId} not found");

        var elevationStream = activity.Streams.FirstOrDefault(s => s.StreamType == "altitude");
        var distanceStream = activity.Streams.FirstOrDefault(s => s.StreamType == "distance");

        List<double> elevations = elevationStream != null
            ? JsonSerializer.Deserialize<List<double>>(elevationStream.Data) ?? new()
            : new();
        List<double> distances = distanceStream != null
            ? JsonSerializer.Deserialize<List<double>>(distanceStream.Data) ?? new()
            : new();

        var metrics = ComputeMetrics(elevations, distances);
        metrics.ActivityId = activityId;
        metrics.DistanceMeters = activity.DistanceMeters;
        metrics.ElevationGainMeters = activity.ElevationGainMeters;

        var existing = await _db.RouteMetrics.FirstOrDefaultAsync(r => r.ActivityId == activityId);
        if (existing != null)
        {
            existing.ElevationPerMile = metrics.ElevationPerMile;
            existing.AvgGrade = metrics.AvgGrade;
            existing.MaxGrade = metrics.MaxGrade;
            existing.GradeDistributionJson = metrics.GradeDistributionJson;
            _db.RouteMetrics.Update(existing);
            await _db.SaveChangesAsync();
            return existing;
        }

        _db.RouteMetrics.Add(metrics);
        await _db.SaveChangesAsync();
        return metrics;
    }

    public RouteMetrics ComputeMetrics(IEnumerable<double> elevations, IEnumerable<double> distances)
    {
        var elevList = elevations.ToList();
        var distList = distances.ToList();

        double totalDist = distList.Count > 0 ? distList.Last() : 0;
        double elevGain = 0;
        var grades = new List<double>();
        var segDistances = new List<double>();

        for (int i = 1; i < elevList.Count && i < distList.Count; i++)
        {
            double elDelta = elevList[i] - elevList[i - 1];
            double dDelta = distList[i] - distList[i - 1];
            if (elDelta > 0) elevGain += elDelta;
            if (dDelta > 0)
            {
                grades.Add(_gradeAnalysis.ComputeGrade(elDelta, dDelta));
                segDistances.Add(dDelta);
            }
        }

        double elevPerMile = totalDist > 0 ? elevGain / (totalDist / 1609.34) : 0;
        var gradeDist = _gradeAnalysis.ComputeGradeDistribution(grades, segDistances);

        return new RouteMetrics
        {
            DistanceMeters = totalDist,
            ElevationGainMeters = elevGain,
            ElevationPerMile = elevPerMile,
            AvgGrade = _gradeAnalysis.ComputeAvgGrade(grades),
            MaxGrade = _gradeAnalysis.ComputeMaxGrade(grades),
            GradeDistributionJson = JsonSerializer.Serialize(gradeDist),
            CreatedAt = DateTime.UtcNow
        };
    }
}
