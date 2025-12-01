using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Services.Models
{
    public class PortfolioRepoDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public List<string> Languages { get; set; } = new();
        public DateTimeOffset? LastCommit { get; set; }

        public int Stars { get; set; }
        public int PullRequests { get; set; }

        public string RepoUrl { get; set; } = string.Empty;
        public string? SiteUrl { get; set; }
    }

}
