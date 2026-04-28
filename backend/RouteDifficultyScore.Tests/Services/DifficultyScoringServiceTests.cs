using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;
using RouteDifficultyScore.Infrastructure.Services;
using Xunit;

namespace RouteDifficultyScore.Tests.Services;

public class DifficultyScoringServiceTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        return new AppDbContext(options);
    }

    [Fact] public void ClassifyScore_ReturnsEasy_WhenBelow40() { var s = new DifficultyScoringService(CreateInMemoryDb(), new UserBaselineService(CreateInMemoryDb())); s.ClassifyScore(30).Should().Be("Easy"); }
    [Fact] public void ClassifyScore_ReturnsModerate_When40To60() { var s = new DifficultyScoringService(CreateInMemoryDb(), new UserBaselineService(CreateInMemoryDb())); s.ClassifyScore(50).Should().Be("Moderate"); }
    [Fact] public void ClassifyScore_ReturnsHard_When60To80() { var s = new DifficultyScoringService(CreateInMemoryDb(), new UserBaselineService(CreateInMemoryDb())); s.ClassifyScore(70).Should().Be("Hard"); }
    [Fact] public void ClassifyScore_ReturnsVeryHard_WhenAbove80() { var s = new DifficultyScoringService(CreateInMemoryDb(), new UserBaselineService(CreateInMemoryDb())); s.ClassifyScore(90).Should().Be("Very Hard"); }

    [Fact]
    public void ComputeElevationScore_NormalizesAgainstUserAverage()
    {
        var db = CreateInMemoryDb();
        var s = new DifficultyScoringService(db, new UserBaselineService(db));
        s.ComputeElevationScore(200, 100).Should().BeApproximately(2.0, 0.001);
    }

    [Fact]
    public void ComputeGradeScore_IsWeightedBySteepness()
    {
        var db = CreateInMemoryDb();
        var s = new DifficultyScoringService(db, new UserBaselineService(db));
        var gradeDist = new GradeDistribution { Grade0To3 = 0.5, Grade3To6 = 0.3, Grade6To9 = 0.1, Grade9Plus = 0.1 };
        s.ComputeGradeScore(gradeDist).Should().BeApproximately(0.8, 0.001);
    }

    [Fact]
    public void ComputeSurfaceScore_ReturnsCorrectMultiplier()
    {
        var db = CreateInMemoryDb();
        var s = new DifficultyScoringService(db, new UserBaselineService(db));
        s.ComputeSurfaceScore(null).Should().Be(1.0);
        s.ComputeSurfaceScore("gravel").Should().Be(1.2);
        s.ComputeSurfaceScore("trail").Should().Be(1.35);
    }

    [Fact]
    public void ComputeEffortDeviationScore_ComputesCorrectDeviation()
    {
        var db = CreateInMemoryDb();
        var s = new DifficultyScoringService(db, new UserBaselineService(db));
        s.ComputeEffortDeviationScore(115, 100).Should().BeApproximately(0.15, 0.001);
    }
}
