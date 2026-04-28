using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.Infrastructure.Services;

public class UserBaselineService : IUserBaselineService
{
    private readonly AppDbContext _db;

    public UserBaselineService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<UserBaseline?> GetBaselineAsync(int userId, int terrainClusterId)
    {
        return await _db.UserBaselines
            .FirstOrDefaultAsync(b => b.UserId == userId && b.TerrainClusterId == terrainClusterId);
    }

    public async Task RecalculateBaselineAsync(int userId)
    {
        var activities = await _db.Activities
            .Include(a => a.RouteMetrics)
            .Where(a => a.UserId == userId && a.RouteMetrics != null)
            .ToListAsync();

        var clusterGroups = activities
            .GroupBy(a => DetermineTerrainCluster(
                a.RouteMetrics!.ElevationPerMile,
                System.Text.Json.JsonSerializer.Deserialize<GradeDistribution>(a.RouteMetrics.GradeDistributionJson) ?? new()));

        foreach (var group in clusterGroups)
        {
            var acts = group.ToList();
            double avgPace = acts.Average(a => a.MovingTimeSeconds / (a.DistanceMeters / 1000.0));
            double avgPower = acts.Where(a => a.AverageWatts.HasValue).Select(a => a.AverageWatts!.Value).DefaultIfEmpty(0).Average();
            double stdDev = ComputeStdDev(acts.Select(a => a.MovingTimeSeconds / (a.DistanceMeters / 1000.0)).ToList());

            var baseline = await _db.UserBaselines.FirstOrDefaultAsync(b => b.UserId == userId && b.TerrainClusterId == group.Key);
            if (baseline == null)
            {
                baseline = new UserBaseline { UserId = userId, TerrainClusterId = group.Key };
                _db.UserBaselines.Add(baseline);
            }
            baseline.AvgPace = avgPace;
            baseline.AvgPower = avgPower;
            baseline.StdDev = stdDev;
            baseline.SampleSize = acts.Count;
        }

        await _db.SaveChangesAsync();
    }

    public int DetermineTerrainCluster(double elevationPerMile, GradeDistribution gradeDistribution)
    {
        if (elevationPerMile < 50) return 0;
        if (elevationPerMile < 150) return 1;
        if (elevationPerMile < 300) return 2;
        return 3;
    }

    public async Task<double> PredictEffortAsync(int userId, RouteMetrics routeMetrics)
    {
        var gradeDistribution = System.Text.Json.JsonSerializer.Deserialize<GradeDistribution>(routeMetrics.GradeDistributionJson) ?? new();
        int clusterId = DetermineTerrainCluster(routeMetrics.ElevationPerMile, gradeDistribution);
        var baseline = await GetBaselineAsync(userId, clusterId);
        return baseline?.AvgPace ?? 0;
    }

    private static double ComputeStdDev(List<double> values)
    {
        if (values.Count < 2) return 0;
        double avg = values.Average();
        double sumSq = values.Sum(v => (v - avg) * (v - avg));
        return Math.Sqrt(sumSq / (values.Count - 1));
    }
}
