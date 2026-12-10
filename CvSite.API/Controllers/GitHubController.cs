using CvSite.Service;
using CvSite.Service.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CvSite.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public GitHubController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        [HttpGet("portfolio")]
        public async Task<ActionResult<List<RepositoryDto>>> GetPortfolio()
        {
            var portfolio = await _gitHubService.GetPortfolioAsync();
            return Ok(portfolio);
        }

        [HttpGet("search")]
        public async Task<ActionResult<List<SearchResultDto>>> SearchRepositories(
            [FromQuery] string? name, [FromQuery] string? language, [FromQuery] string? userName)
        {
            var results = await _gitHubService.SearchRepositoriesAsync(name, language, userName);
            return Ok(results);
        }
    }
}
