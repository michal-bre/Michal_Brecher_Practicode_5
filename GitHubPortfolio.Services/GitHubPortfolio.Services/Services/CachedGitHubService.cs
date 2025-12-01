using GitHubPortfolio.Services.Models;
using GitHubPortfolio.Services.Options;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;

public class CachedGitHubService : IGitHubService
{
    private readonly IGitHubService _inner;
    private readonly IMemoryCache _cache;
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;

    private const string PortfolioCacheKey = "portfolio-cache";
    private const string LastFetchedAtCacheKey = "portfolio-last-fetched-at";

    public CachedGitHubService(
        IGitHubService inner,
        IMemoryCache cache,
        IOptions<GitHubOptions> options)
    {
        _inner = inner;
        _cache = cache;
        _options = options.Value;

        // client לבדיקה מהירה של פעילות
        _client = new GitHubClient(new ProductHeaderValue("portfolio-app-cache"))
        {
            Credentials = new Credentials(_options.Token)
        };
    }

    public async Task<List<PortfolioRepoDto>> GetPortfolioAsync()
    {
        // נסה להביא מה-cache
        var hasPortfolio = _cache.TryGetValue(PortfolioCacheKey, out List<PortfolioRepoDto>? portfolio);
        var hasLastFetched = _cache.TryGetValue(LastFetchedAtCacheKey, out DateTimeOffset lastFetchedAt);

        // אם אין כלום ב-cache – שולפים ישר מהשירות הפנימי
        if (!hasPortfolio || !hasLastFetched)
        {
            var fresh = await FetchAndCachePortfolioAsync();
            return fresh;
        }

        // יש cache – נבדוק אם הייתה פעילות חדשה מאז
        var hasUpdates = await HasUserUpdatedSinceAsync(lastFetchedAt);
        if (hasUpdates)
        {
            var fresh = await FetchAndCachePortfolioAsync();
            return fresh;
        }

        // לא היו עדכונים – מחזירים מה-cache
        return portfolio!;
    }

    public Task<List<PortfolioRepoDto>> SearchRepositoriesAsync(
        string? repoName, string? language, string? userName)
    {
        // אין cache לחיפוש – פשוט מעבירים הלאה
        return _inner.SearchRepositoriesAsync(repoName, language, userName);
    }

    // ---------- פונקציות עזר פרטיות ----------

    private async Task<List<PortfolioRepoDto>> FetchAndCachePortfolioAsync()
    {
        var fresh = await _inner.GetPortfolioAsync();

        var now = DateTimeOffset.UtcNow;

        _cache.Set(PortfolioCacheKey, fresh);
        _cache.Set(LastFetchedAtCacheKey, now);

        return fresh;
    }

    private async Task<bool> HasUserUpdatedSinceAsync(DateTimeOffset lastFetchedAt)
    {
        var events = await _client.Activity.Events.GetAllUserPerformed(
        _options.UserName,
        new ApiOptions { PageSize = 1, PageCount = 1 });

        var lastEvent = events.FirstOrDefault();
        if (lastEvent == null)
            return false;

        var lastActivityTime = lastEvent.CreatedAt;
        return lastActivityTime > lastFetchedAt;

    }
}
