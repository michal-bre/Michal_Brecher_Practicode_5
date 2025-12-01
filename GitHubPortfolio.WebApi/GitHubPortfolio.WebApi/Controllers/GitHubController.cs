using GitHubPortfolio.Services.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _service;

    public GitHubController(IGitHubService service)
    {
        _service = service;
    }

    [HttpGet("portfolio")]
    public async Task<IActionResult> GetPortfolio() =>
        Ok(await _service.GetPortfolioAsync());

    [HttpGet("search")]
    public async Task<ActionResult<List<PortfolioRepoDto>>> Search(
            [FromQuery] string? repoName,
            [FromQuery] string? language,
            [FromQuery] string? userName)
    {
        var result = await _service.SearchRepositoriesAsync(repoName, language, userName);
        return Ok(result);
    }
}