using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IStravaService stravaService, AppDbContext db, IConfiguration config, ILogger<AuthController> logger) : ControllerBase
{
    [HttpGet("strava/login")]
    public IActionResult StravaLogin()
    {
        var redirectUri = config["Strava:RedirectUri"] ?? "http://localhost:5105/api/auth/strava/callback";
        var url = stravaService.GetAuthorizationUrl(redirectUri);
        return Redirect(url);
    }

    [HttpGet("strava/callback")]
    public async Task<IActionResult> StravaCallback([FromQuery] string code, [FromQuery] string? state = null, [FromQuery] string? error = null)
    {
        if (!string.IsNullOrEmpty(error))
            return BadRequest(new { error = "Strava authorization denied" });

        var tokenData = await stravaService.ExchangeCodeForTokenAsync(code);
        var athleteId = tokenData.Athlete.Id.ToString();

        var user = await db.Users.FirstOrDefaultAsync(u => u.StravaAthleteId == athleteId);
        if (user == null)
        {
            user = new User
            {
                StravaAthleteId = athleteId,
                AccessToken = tokenData.AccessToken,
                RefreshToken = tokenData.RefreshToken,
                TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenData.ExpiresAt).UtcDateTime
            };
            db.Users.Add(user);
        }
        else
        {
            user.AccessToken = tokenData.AccessToken;
            user.RefreshToken = tokenData.RefreshToken;
            user.TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenData.ExpiresAt).UtcDateTime;
        }
        await db.SaveChangesAsync();

        var frontendBaseUrl = config["Frontend:BaseUrl"] ?? "http://localhost:4200";
        return Redirect($"{frontendBaseUrl.TrimEnd('/')}/dashboard?userId={user.Id}");
    }
}
