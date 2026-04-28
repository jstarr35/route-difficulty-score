namespace RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

public interface IDifficultyScoringService
{
    Task<DifficultyScore> ComputeScoreAsync(int activityId);
    Task<DifficultyScore> ComputeScoreForRouteAsync(RouteMetrics routeMetrics, int userId);
    double ComputeElevationScore(double elevationPerMile, double userAvgElevationPerMile);
    double ComputeGradeScore(GradeDistribution gradeDistribution);
    double ComputeSurfaceScore(string? surfaceType);
    double ComputeWeatherScore(WeatherSnapshot? weatherSnapshot);
    double ComputeEffortDeviationScore(double predictedEffort, double baselineEffort);
    string ClassifyScore(double score);
    double ComputePercentile(int userId, double score);
}
