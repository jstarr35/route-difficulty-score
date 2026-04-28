namespace RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

public interface IGradeAnalysisService
{
    double ComputeGrade(double elevationDelta, double horizontalDistance);
    GradeDistribution ComputeGradeDistribution(IEnumerable<double> grades, IEnumerable<double> segmentDistances);
    double ComputeMaxGrade(IEnumerable<double> grades);
    double ComputeAvgGrade(IEnumerable<double> grades);
}
