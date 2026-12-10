using CvSite.Service;
using CvSite.Service.DTOs;
using Microsoft.Extensions.Caching.Memory;

namespace CvSite.API.Services
{
    public class CachedGitHubService : IGitHubService
    {
        private const string PortfolioCacheKey = "portfolio";

        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;

        public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            var lastActivity = await _inner.GetLastActivityDateAsync();

            if (_cache.TryGetValue(PortfolioCacheKey, out PortfolioCacheEntry? entry) && entry != null
                && (lastActivity == null || lastActivity <= entry.CachedAtUtc))
            {
                return entry.Portfolio;
            }

            var fetchStartedAtUtc = DateTimeOffset.UtcNow;
            var portfolio = await _inner.GetPortfolioAsync();

            var cacheOptions = new MemoryCacheEntryOptions()
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));
            _cache.Set(PortfolioCacheKey,
                new PortfolioCacheEntry { Portfolio = portfolio, CachedAtUtc = fetchStartedAtUtc },
                cacheOptions);

            return portfolio;
        }

        public Task<List<SearchResultDto>> SearchRepositoriesAsync(string? name, string? language, string? userName)
        {
            return _inner.SearchRepositoriesAsync(name, language, userName);
        }

        public Task<DateTimeOffset?> GetLastActivityDateAsync()
        {
            return _inner.GetLastActivityDateAsync();
        }

        private class PortfolioCacheEntry
        {
            public List<RepositoryDto> Portfolio { get; set; } = new();
            public DateTimeOffset CachedAtUtc { get; set; }
        }
    }
}
