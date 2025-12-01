using GitHubPortfolio.Services.Models;
using GitHubPortfolio.Services.Options;
using Microsoft.Extensions.Options;
using Octokit;
using System.Net.Http.Headers;
using System.Net;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;

        _client = new GitHubClient(new Octokit.ProductHeaderValue("portfolio-app"));
        _client.Credentials = new Octokit.Credentials(_options.Token);
    }


    // ✅ GetPortfolio – על החשבון האישי של בעל האתר
    public async Task<List<PortfolioRepoDto>> GetPortfolioAsync()
    {
        var repos = await _client.Repository.GetAllForUser(_options.UserName);

        var list = new List<PortfolioRepoDto>();

        foreach (var repo in repos)
        {
            // שפות
            var languagesDict = await _client.Repository.GetAllLanguages(repo.Owner.Login, repo.Name);
            var languages = languagesDict.Select(l => l.Name).ToList();

            // קומיט אחרון – משתמשים ב-PushedAt (פשוט)
            var lastCommit = repo.PushedAt;

            // כוכבים
            var stars = repo.StargazersCount;

            // pull requests (אפשר גם רק פתוחים)
            var pulls = await _client.PullRequest.GetAllForRepository(
                repo.Owner.Login,
                repo.Name,
                new PullRequestRequest { State = ItemStateFilter.All });

            list.Add(new PortfolioRepoDto
            {
                Name = repo.Name,
                Description = repo.Description,
                Languages = languages,
                LastCommit = lastCommit,
                Stars = stars,
                PullRequests = pulls.Count,
                RepoUrl = repo.HtmlUrl,
                SiteUrl = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage
            });
        }

        return list;
    }

    // ✅ SearchRepositories – חיפוש כללי ב-GitHub (public)
    public async Task<List<PortfolioRepoDto>> SearchRepositoriesAsync(
     string? repoName,
     string? language,
     string? userName)
    {
        // 👇 אם אין repoName – נשתמש בברירת מחדל
        var term = string.IsNullOrWhiteSpace(repoName)
            ? "stars:>=0"      // או כל term אחר שתרצי
            : repoName;

        var publicClient = new GitHubClient(new Octokit.ProductHeaderValue("portfolio-app-public"));

        var request = new SearchRepositoriesRequest(term);

        if (!string.IsNullOrWhiteSpace(language) &&
            Enum.TryParse<Language>(language, true, out var langEnum))
        {
            request.Language = langEnum;
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            request.User = userName;
        }

        var result = await publicClient.Search.SearchRepo(request);

        return result.Items.Select(repo => new PortfolioRepoDto
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = string.IsNullOrWhiteSpace(repo.Language)
                ? new List<string>()
                : new List<string> { repo.Language },
            LastCommit = repo.PushedAt,
            Stars = repo.StargazersCount,
            PullRequests = repo.OpenIssuesCount,
            RepoUrl = repo.HtmlUrl,
            SiteUrl = string.IsNullOrWhiteSpace(repo.Homepage) ? null : repo.Homepage
        }).ToList();
    }

}
