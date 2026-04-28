namespace RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;

public interface IWeatherService
{
    Task<WeatherSnapshot?> FetchWeatherAsync(double latitude, double longitude, DateTime dateTime);
    double ComputeWeatherScore(WeatherSnapshot snapshot, double routeDirection);
}
