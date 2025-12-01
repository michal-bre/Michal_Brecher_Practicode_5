using GitHubPortfolio.Services.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<GitHubOptions>(
    builder.Configuration.GetSection("GitHub"));


builder.Services.AddMemoryCache();

// השירות המקורי
builder.Services.AddTransient<GitHubService>();

// ה-Decorator עם cache + בדיקת פעילות
builder.Services.AddTransient<IGitHubService>(sp =>
{
    var inner = sp.GetRequiredService<GitHubService>();
    var cache = sp.GetRequiredService<IMemoryCache>();
    var options = sp.GetRequiredService<IOptions<GitHubOptions>>();
    return new CachedGitHubService(inner, cache, options);
});


builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.MapControllers();
app.UseSwagger();
app.UseSwaggerUI();

app.Run();
