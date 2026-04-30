using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.Infrastructure.Services;

public class RouteAnalysisService(AppDbContext db, IGradeAnalysisService gradeAnalysis) : IRouteAnalysisService
{
    public async Task<RouteMetrics> AnalyzeRouteAsync(int activityId)
    {
        var activity = await db.Activities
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
        if (metrics.DistanceMeters <= 0)
            metrics.DistanceMeters = activity.DistanceMeters;
        if (metrics.ElevationGainMeters <= 0)
            metrics.ElevationGainMeters = activity.ElevationGainMeters;
        if (metrics.ElevationPerMile <= 0 && metrics.DistanceMeters > 0 && metrics.ElevationGainMeters > 0)
            metrics.ElevationPerMile = metrics.ElevationGainMeters / (metrics.DistanceMeters / 1609.34);

        var existing = await db.RouteMetrics.FirstOrDefaultAsync(r => r.ActivityId == activityId);
        if (existing != null)
        {
            existing.DistanceMeters = metrics.DistanceMeters;
            existing.ElevationGainMeters = metrics.ElevationGainMeters;
            existing.ElevationPerMile = metrics.ElevationPerMile;
            existing.AvgGrade = metrics.AvgGrade;
            existing.MaxGrade = metrics.MaxGrade;
            existing.GradeDistributionJson = metrics.GradeDistributionJson;
            existing.SurfaceType = metrics.SurfaceType;
            db.RouteMetrics.Update(existing);
            await db.SaveChangesAsync();
            return existing;
        }

        db.RouteMetrics.Add(metrics);
        await db.SaveChangesAsync();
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
                grades.Add(gradeAnalysis.ComputeGrade(elDelta, dDelta));
                segDistances.Add(dDelta);
            }
        }

        double elevPerMile = totalDist > 0 ? elevGain / (totalDist / 1609.34) : 0;
        var gradeDist = gradeAnalysis.ComputeGradeDistribution(grades, segDistances);

        return new RouteMetrics
        {
            DistanceMeters = totalDist,
            ElevationGainMeters = elevGain,
            ElevationPerMile = elevPerMile,
            AvgGrade = gradeAnalysis.ComputeAvgGrade(grades),
            MaxGrade = gradeAnalysis.ComputeMaxGrade(grades),
            GradeDistributionJson = JsonSerializer.Serialize(gradeDist),
            CreatedAt = DateTime.UtcNow
        };
    }
}
