using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

namespace RouteDifficultyScore.Infrastructure.Services;

public class GradeAnalysisService : IGradeAnalysisService
{
    public double ComputeGrade(double elevationDelta, double horizontalDistance)
    {
        if (horizontalDistance <= 0) return 0;
        return elevationDelta / horizontalDistance;
    }

    public GradeDistribution ComputeGradeDistribution(IEnumerable<double> grades, IEnumerable<double> segmentDistances)
    {
        var gradeList = grades.ToList();
        var distList = segmentDistances.ToList();

        if (gradeList.Count == 0) return new GradeDistribution();

        double total = distList.Count == gradeList.Count ? distList.Sum() : gradeList.Count;
        double d0to3 = 0, d3to6 = 0, d6to9 = 0, d9plus = 0;

        for (int i = 0; i < gradeList.Count; i++)
        {
            double grade = Math.Abs(gradeList[i]) * 100;
            double dist = distList.Count == gradeList.Count ? distList[i] : 1.0;

            if (grade < 3) d0to3 += dist;
            else if (grade < 6) d3to6 += dist;
            else if (grade < 9) d6to9 += dist;
            else d9plus += dist;
        }

        return new GradeDistribution
        {
            Grade0To3 = total > 0 ? d0to3 / total : 0,
            Grade3To6 = total > 0 ? d3to6 / total : 0,
            Grade6To9 = total > 0 ? d6to9 / total : 0,
            Grade9Plus = total > 0 ? d9plus / total : 0
        };
    }

    public double ComputeMaxGrade(IEnumerable<double> grades)
    {
        var list = grades.ToList();
        return list.Count == 0 ? 0 : list.Max(g => Math.Abs(g));
    }

    public double ComputeAvgGrade(IEnumerable<double> grades)
    {
        var list = grades.ToList();
        return list.Count == 0 ? 0 : list.Average(g => Math.Abs(g));
    }
}
