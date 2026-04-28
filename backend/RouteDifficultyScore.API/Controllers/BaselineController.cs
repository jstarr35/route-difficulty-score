using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.DTOs;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Infrastructure.Data;

namespace RouteDifficultyScore.API.Controllers;

[ApiController]
[Route("api/baseline")]
public class BaselineController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IUserBaselineService _baselineService;

    public BaselineController(AppDbContext db, IUserBaselineService baselineService)
    {
        _db = db;
        _baselineService = baselineService;
    }

    [HttpGet]
    public async Task<ActionResult<UserBaselineDto>> GetBaseline([FromQuery] int userId)
    {
        var baselines = await _db.UserBaselines.Where(b => b.UserId == userId).ToListAsync();
        return Ok(new UserBaselineDto
        {
            UserId = userId,
            Clusters = baselines.Select(b => new BaselineClusterDto
            {
                TerrainClusterId = b.TerrainClusterId, AvgPace = b.AvgPace,
                AvgPower = b.AvgPower, StdDev = b.StdDev, SampleSize = b.SampleSize
            }).ToList()
        });
    }
}
