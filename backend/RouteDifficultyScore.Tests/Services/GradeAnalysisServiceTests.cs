using FluentAssertions;
using RouteDifficultyScore.Infrastructure.Services;
using Xunit;

namespace RouteDifficultyScore.Tests.Services;

public class GradeAnalysisServiceTests
{
    private readonly GradeAnalysisService _service = new();

    [Fact]
    public void ComputeGrade_ReturnsCorrectGrade()
    {
        _service.ComputeGrade(10, 100).Should().BeApproximately(0.1, 0.001);
    }

    [Fact]
    public void ComputeGrade_ReturnsZeroForZeroDistance()
    {
        _service.ComputeGrade(10, 0).Should().Be(0);
    }

    [Fact]
    public void ComputeGradeDistribution_BucketsProperly()
    {
        var grades = new double[] { 0.01, 0.04, 0.07, 0.10 };
        var distances = new double[] { 100, 100, 100, 100 };
        var dist = _service.ComputeGradeDistribution(grades, distances);
        dist.Grade0To3.Should().BeApproximately(0.25, 0.01);
        dist.Grade3To6.Should().BeApproximately(0.25, 0.01);
        dist.Grade6To9.Should().BeApproximately(0.25, 0.01);
        dist.Grade9Plus.Should().BeApproximately(0.25, 0.01);
    }

    [Fact]
    public void ComputeGradeDistribution_HandlesEmptyInput()
    {
        var dist = _service.ComputeGradeDistribution(Array.Empty<double>(), Array.Empty<double>());
        dist.Grade0To3.Should().Be(0);
    }

    [Fact]
    public void ComputeMaxGrade_ReturnsMax()
    {
        _service.ComputeMaxGrade(new double[] { 0.01, -0.08, 0.05 }).Should().BeApproximately(0.08, 0.001);
    }

    [Fact]
    public void ComputeAvgGrade_ReturnsAverage()
    {
        _service.ComputeAvgGrade(new double[] { 0.02, 0.04, 0.06 }).Should().BeApproximately(0.04, 0.001);
    }
}
