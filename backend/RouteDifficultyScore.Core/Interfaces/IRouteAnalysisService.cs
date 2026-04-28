namespace RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

public interface IRouteAnalysisService
{
    Task<RouteMetrics> AnalyzeRouteAsync(int activityId);
    RouteMetrics ComputeMetrics(IEnumerable<double> elevations, IEnumerable<double> distances);
}
