using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

namespace RouteDifficultyScore.Infrastructure.Services;

public class WeatherService : IWeatherService
{
    public Task<WeatherSnapshot?> FetchWeatherAsync(double latitude, double longitude, DateTime dateTime)
    {
        return Task.FromResult<WeatherSnapshot?>(null);
    }

    public double ComputeWeatherScore(WeatherSnapshot snapshot, double routeDirection)
    {
        double score = 1.0;
        double windAngle = Math.Abs(snapshot.WindDirection - routeDirection) % 360;
        if (windAngle > 180) windAngle = 360 - windAngle;
        double headwindFactor = Math.Cos(windAngle * Math.PI / 180);
        score += headwindFactor * snapshot.WindSpeed * 0.01;
        if (snapshot.Temperature > 30) score += 0.15;
        else if (snapshot.Temperature > 25) score += 0.05;
        return score;
    }
}
