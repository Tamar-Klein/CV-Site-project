using Microsoft.Extensions.Options;
using Octokit;
using Portfolio.Services.Interfaces;
using Portfolio.Services.Models;
using Portfolio.Services.Options;
using System.Text;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _gitHubClient;
    private readonly string _userName;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        // הזרקת ההגדרות והוצאת המידע
        var config = options.Value;
        _userName = config.UserName;

        // יצירת ה-Client עם הטוקן להזדהות
        _gitHubClient = new GitHubClient(new Octokit.ProductHeaderValue(config.UserAgent))
        {
            Credentials = new Credentials(config.AccessToken)
        };
    }

    // --- מימוש IGitHubService ---

    // פונקציית GetPortfolio: מביאה את כל המאגרים של המשתמש האישי
    public async Task<IEnumerable<RepositoryItem>> GetPortfolioAsync()
    {
        // 1. שליפת רשימת המאגרים
        var repos = await _gitHubClient.Repository.GetAllForUser(_userName);
        var portfolio = new List<RepositoryItem>();

        foreach (var repo in repos)
        {
            // 2. שליפת שפות (דרוש קריאה נוספת ל-API)
            var repoLanguages = await _gitHubClient.Repository.GetAllLanguages(_userName, repo.Name);
            var languages = repoLanguages.Select(l => l.Name).ToList();

            // 3. שליפת תאריך הקומיט האחרון (דרוש קריאה נוספת ל-API)
            // שולפים רק את הקומיט האחרון
            var commits = await _gitHubClient.Repository.Commit.GetAll(_userName, repo.Name, new ApiOptions { PageSize = 1, PageCount = 1 });
            var lastCommitDate = commits.FirstOrDefault()?.Commit.Committer.Date.DateTime ?? repo.UpdatedAt.DateTime;

            // 4. שליפת מספר Pull Requests פתוחים
            var prs = await _gitHubClient.PullRequest.GetAllForRepository(_userName, repo.Name, new PullRequestRequest { State = ItemStateFilter.Open });

            portfolio.Add(new RepositoryItem
            {
                Name = repo.Name,
                Description = repo.Description,
                HtmlUrl = repo.HtmlUrl,
                Homepage = repo.Homepage,
                StargazersCount = repo.StargazersCount,
                LastCommitDate = lastCommitDate,
                PullRequestCount = prs.Count,
                Languages = languages
            });
        }

        return portfolio;
    }

    // פונקציית GetLastActivityDate (חלק מהאתגר)
    public async Task<DateTimeOffset> GetLastActivityDateAsync()
    {
        // שליפת אירועים (פעולות) של המשתמש האישי
        var events = await _gitHubClient.Activity.Events.GetAllUserPerformed(_userName);

        // האירוע הראשון ברשימה הוא הפעולה האחרונה
        var lastActivity = events.FirstOrDefault();

        return lastActivity?.CreatedAt ?? DateTimeOffset.MinValue;
    }

    public async Task<IEnumerable<RepositoryItem>> SearchRepositoriesAsync(string repoName, string language, string userName)
    {
        // 1. בניית רשימת מילים לחיפוש
        var queryTerms = new List<string>();

        if (!string.IsNullOrWhiteSpace(repoName))
        {
            queryTerms.Add(repoName);
        }

        if (!string.IsNullOrWhiteSpace(language))
        {
            queryTerms.Add($"language:{language}");
        }

        if (!string.IsNullOrWhiteSpace(userName))
        {
            queryTerms.Add($"user:{userName}");
        }

        // אם אין שם מאגר, נוסיף is:public כדי שהחיפוש לא יהיה ריק
        if (string.IsNullOrWhiteSpace(repoName))
        {
            queryTerms.Add("is:public");
        }

        var finalTerm = string.Join(" ", queryTerms);

        var request = new SearchRepositoriesRequest(finalTerm)
        {
            SortField = RepoSearchSort.Stars,
            Order = SortDirection.Descending,
            PerPage = 20
        };

        var result = await _gitHubClient.Search.SearchRepo(request);

        var searchResults = new List<RepositoryItem>();

        foreach (var repo in result.Items)
        {
            DateTime lastCommitDate = repo.UpdatedAt.DateTime;
            if (repo.PushedAt.HasValue)
            {
                lastCommitDate = repo.PushedAt.Value.DateTime;
            }

            var languages = new List<string>();
            if (!string.IsNullOrEmpty(repo.Language))
            {
                languages.Add(repo.Language);
            }

            searchResults.Add(new RepositoryItem
            {
                Name = repo.Name,
                Description = repo.Description,
                HtmlUrl = repo.HtmlUrl,
                Homepage = repo.Homepage,
                StargazersCount = repo.StargazersCount,
                LastCommitDate = lastCommitDate,
                PullRequestCount = 0,
                Languages = languages
            });
        }

        return searchResults;
    }
}