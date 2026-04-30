using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Infrastructure;
using RouteDifficultyScore.Infrastructure.Data;
using RouteDifficultyScore.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();
builder.Services.AddHttpClient<StravaApiClient>(client =>
{
    client.BaseAddress = new Uri("https://www.strava.com/");
});
builder.Services.AddHttpClient<IStravaService, StravaService>();
builder.Services.AddScoped<IGradeAnalysisService, GradeAnalysisService>();
builder.Services.AddScoped<IRouteAnalysisService, RouteAnalysisService>();
builder.Services.AddScoped<IUserBaselineService, UserBaselineService>();
builder.Services.AddScoped<IDifficultyScoringService, DifficultyScoringService>();
builder.Services.AddScoped<IActivityIngestionService, ActivityIngestionService>();
builder.Services.AddScoped<IWeatherService, WeatherService>();
var frontEndUrl = builder.Configuration["Frontend:BaseUrl"] ?? string.Empty;
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins(frontEndUrl).AllowAnyMethod().AllowAnyHeader());
});
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire");
app.MapControllers();
app.Run();
