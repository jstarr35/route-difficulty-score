namespace RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

public interface IUserBaselineService
{
    Task<UserBaseline?> GetBaselineAsync(int userId, int terrainClusterId);
    Task RecalculateBaselineAsync(int userId);
    int DetermineTerrainCluster(double elevationPerMile, GradeDistribution gradeDistribution);
    Task<double> PredictEffortAsync(int userId, RouteMetrics routeMetrics);
}
