using Hangfire;
using Hangfire.MemoryStorage;
using Microsoft.EntityFrameworkCore;
using RouteDifficultyScore.Core.Interfaces;
using RouteDifficultyScore.Infrastructure.Data;
using RouteDifficultyScore.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Server=localhost;Database=RouteDifficultyScore;Trusted_Connection=True;TrustServerCertificate=True";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
builder.Services.AddHangfire(config => config.UseMemoryStorage());
builder.Services.AddHangfireServer();
builder.Services.AddHttpClient<IStravaService, StravaService>();
builder.Services.AddScoped<IGradeAnalysisService, GradeAnalysisService>();
builder.Services.AddScoped<IRouteAnalysisService, RouteAnalysisService>();
builder.Services.AddScoped<IUserBaselineService, UserBaselineService>();
builder.Services.AddScoped<IDifficultyScoringService, DifficultyScoringService>();
builder.Services.AddScoped<IActivityIngestionService, ActivityIngestionService>();
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:4200").AllowAnyMethod().AllowAnyHeader());
});
var app = builder.Build();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseCors();
app.UseAuthorization();
app.UseHangfireDashboard("/hangfire");
app.MapControllers();
app.Run();
