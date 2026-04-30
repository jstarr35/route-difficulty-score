namespace RouteDifficultyScore.Core.Interfaces;

public interface IActivityIngestionService
{
    Task SyncActivitiesAsync(int userId);
    Task ProcessActivityMetricsAsync(int activityId);
    Task RecalculateBaselineAndScoresAsync(int userId);
}
