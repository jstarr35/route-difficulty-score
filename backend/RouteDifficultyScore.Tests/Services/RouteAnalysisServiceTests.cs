using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Infrastructure.Data;
using RouteDifficultyScore.Infrastructure.Services;
using Xunit;

namespace RouteDifficultyScore.Tests.Services;

public class RouteAnalysisServiceTests
{
    private static AppDbContext CreateInMemoryDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString()).Options;
        return new AppDbContext(options);
    }

    [Fact]
    public void ComputeMetrics_CalculatesElevationPerMile()
    {
        var service = new RouteAnalysisService(CreateInMemoryDb(), new GradeAnalysisService());
        var metrics = service.ComputeMetrics(new double[] { 0, 50, 100, 150 }, new double[] { 0, 1000, 2000, 3000 });
        metrics.ElevationPerMile.Should().BeApproximately(80.5, 1.0);
    }

    [Fact]
    public void ComputeMetrics_HandlesEmptyInput()
    {
        var service = new RouteAnalysisService(CreateInMemoryDb(), new GradeAnalysisService());
        var metrics = service.ComputeMetrics(Array.Empty<double>(), Array.Empty<double>());
        metrics.ElevationPerMile.Should().Be(0);
        metrics.ElevationGainMeters.Should().Be(0);
    }

    [Fact]
    public void ComputeMetrics_OnlyCountsPositiveElevationGain()
    {
        var service = new RouteAnalysisService(CreateInMemoryDb(), new GradeAnalysisService());
        var metrics = service.ComputeMetrics(new double[] { 0, 100, 50, 150 }, new double[] { 0, 1000, 2000, 3000 });
        metrics.ElevationGainMeters.Should().BeApproximately(200, 0.1);
    }
}
