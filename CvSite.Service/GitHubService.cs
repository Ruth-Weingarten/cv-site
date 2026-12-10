using CvSite.Service.DTOs;
using Microsoft.Extensions.Options;
using Octokit;

namespace CvSite.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubOptions _options;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _options = options.Value;
            _client = new GitHubClient(new ProductHeaderValue("cv-site"));
            _client.Credentials = new Credentials(_options.Token);
        }

        public async Task<List<RepositoryDto>> GetPortfolioAsync()
        {
            var repositories = await _client.Repository.GetAllForUser(_options.UserName);
            var result = new List<RepositoryDto>();

            foreach (var repo in repositories)
            {
                var languages = await _client.Repository.GetAllLanguages(repo.Id);
                var pullRequests = await _client.PullRequest.GetAllForRepository(
                    repo.Id, new PullRequestRequest { State = ItemStateFilter.All });
                var lastCommitDate = await GetLastCommitDateAsync(repo.Id);

                result.Add(new RepositoryDto
                {
                    Name = repo.Name,
                    Description = repo.Description,
                    HtmlUrl = repo.HtmlUrl,
                    Homepage = repo.Homepage,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommitDate = lastCommitDate,
                    Stars = repo.StargazersCount,
                    PullRequestsCount = pullRequests.Count
                });
            }

            return result;
        }

        private async Task<DateTimeOffset?> GetLastCommitDateAsync(long repositoryId)
        {
            try
            {
                var commits = await _client.Repository.Commit.GetAll(
                    repositoryId, new ApiOptions { PageSize = 1, PageCount = 1 });
                return commits.FirstOrDefault()?.Commit.Author.Date;
            }
            catch (ApiException)
            {
                return null;
            }
        }

        public async Task<List<SearchResultDto>> SearchRepositoriesAsync(string? name, string? language, string? userName)
        {
            if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(language) && string.IsNullOrWhiteSpace(userName))
            {
                return new List<SearchResultDto>();
            }

            var request = string.IsNullOrWhiteSpace(name)
                ? new SearchRepositoriesRequest()
                : new SearchRepositoriesRequest(name) { In = new[] { InQualifier.Name } };

            if (!string.IsNullOrWhiteSpace(userName))
            {
                request.User = userName;
            }

            if (!string.IsNullOrWhiteSpace(language))
            {
                var languageName = language.Replace("#", "Sharp").Replace("+", "Plus");
                if (!Enum.TryParse<Language>(languageName, true, out var parsedLanguage))
                {
                    return new List<SearchResultDto>();
                }
                request.Language = parsedLanguage;
            }

            var result = await _client.Search.SearchRepo(request);

            return result.Items.Select(repo => new SearchResultDto
            {
                Name = repo.Name,
                Owner = repo.Owner.Login,
                Description = repo.Description,
                Language = repo.Language,
                Stars = repo.StargazersCount,
                HtmlUrl = repo.HtmlUrl
            }).ToList();
        }

        public async Task<DateTimeOffset?> GetLastActivityDateAsync()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(
                _options.UserName, new ApiOptions { PageSize = 1, PageCount = 1 });
            return events.FirstOrDefault()?.CreatedAt;
        }
    }
}
