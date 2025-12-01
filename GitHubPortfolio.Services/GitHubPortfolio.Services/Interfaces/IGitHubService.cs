using GitHubPortfolio.Services.Models;
using Microsoft.Extensions.Options;
using Octokit;

public interface IGitHubService
{
    Task<List<PortfolioRepoDto>> GetPortfolioAsync();
    Task<List<PortfolioRepoDto>> SearchRepositoriesAsync(
        string? repoName,
        string? language,
        string? userName);
}
