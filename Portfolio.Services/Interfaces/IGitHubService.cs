using Portfolio.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfolio.Services.Interfaces
{
    public interface IGitHubService
    {
        // מחזירה את כל המאגרים של המשתמש האישי (Portfolio)
        Task<IEnumerable<RepositoryItem>> GetPortfolioAsync();

        // מחפשת מאגרים ציבוריים (נממש בהמשך)
        Task<IEnumerable<RepositoryItem>> SearchRepositoriesAsync(string repoName, string language, string userName);

        // אתגר: שליפת תאריך הפעילות האחרון
        Task<DateTimeOffset> GetLastActivityDateAsync();
    }
}
