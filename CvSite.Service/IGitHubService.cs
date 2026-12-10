using CvSite.Service.DTOs;

namespace CvSite.Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryDto>> GetPortfolioAsync();
        Task<List<SearchResultDto>> SearchRepositoriesAsync(string? name, string? language, string? userName);
        Task<DateTimeOffset?> GetLastActivityDateAsync();
    }
}
