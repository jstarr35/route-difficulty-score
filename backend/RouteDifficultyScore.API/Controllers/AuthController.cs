using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Core.Models;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IStravaService _stravaService;
    private readonly AppDbContext _db;

    public AuthController(IStravaService stravaService, AppDbContext db)
    {
        _stravaService = stravaService;
        _db = db;
    }

    [HttpGet("strava/login")]
    public IActionResult StravaLogin()
    {
        string state = Guid.NewGuid().ToString("N");
        string url = _stravaService.GetAuthorizationUrl(state);
        return Redirect(url);
    }

    [HttpGet("strava/callback")]
    public async Task<IActionResult> StravaCallback([FromQuery] string code, [FromQuery] string state, [FromQuery] string? error = null)
    {
        if (!string.IsNullOrEmpty(error))
            return BadRequest(new { error = "Strava authorization denied" });

        var tokenData = await _stravaService.ExchangeCodeForTokenAsync(code);
        var athleteId = tokenData.Athlete.Id.ToString();

        var user = await _db.Users.FirstOrDefaultAsync(u => u.StravaAthleteId == athleteId);
        if (user == null)
        {
            user = new User
            {
                StravaAthleteId = athleteId,
                AccessToken = tokenData.AccessToken,
                RefreshToken = tokenData.RefreshToken,
                TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenData.ExpiresAt).UtcDateTime
            };
            _db.Users.Add(user);
        }
        else
        {
            user.AccessToken = tokenData.AccessToken;
            user.RefreshToken = tokenData.RefreshToken;
            user.TokenExpiry = DateTimeOffset.FromUnixTimeSeconds(tokenData.ExpiresAt).UtcDateTime;
        }
        await _db.SaveChangesAsync();
        return Redirect($"{Request.Scheme}://{Request.Host}/dashboard?userId={user.Id}");
    }
}
