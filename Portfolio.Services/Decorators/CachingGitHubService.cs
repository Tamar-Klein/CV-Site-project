using Microsoft.Extensions.Caching.Memory;
using Octokit.Internal;
using Portfolio.Services.Interfaces;
using Portfolio.Services.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfolio.Services.Decorators
{
    public class CachingGitHubService : IGitHubService
    {
        private readonly IGitHubService _decorated;
        private readonly IMemoryCache _memoryCache;

        // מפתחות Cache קבועים
        private const string LastActivityDateCacheKey = "LastActivityDate";
        private const string PortfolioCacheKey = "PortfolioItems";


        public CachingGitHubService(IGitHubService decorated, IMemoryCache memoryCache)
        {
            _decorated = decorated; // זהו ה-GitHubService המקורי (ה"עטוף")
            _memoryCache = memoryCache;
        }

        // הפונקציה המרכזית: GetPortfolio
        public async Task<IEnumerable<RepositoryItem>> GetPortfolioAsync()
        {
            // 1. נסה לשלוף את הנתונים מה-Cache
            if (_memoryCache.TryGetValue(PortfolioCacheKey, out IEnumerable<RepositoryItem> portfolio))
            {
                // 2. נשלפו נתונים – בצע אימות מול GitHub

                // שליפת תאריך הפעילות האחרון השמור
                var lastCachedActivity = _memoryCache.Get<DateTimeOffset>(LastActivityDateCacheKey);

                // שליפת תאריך הפעילות הנוכחי (קריאה מהירה ל-GitHub)
                var currentLastActivity = await _decorated.GetLastActivityDateAsync();

                if (currentLastActivity <= lastCachedActivity)
                {
                    // ה-Cache טרי! לא בוצעו שינויים מאז השליפה האחרונה.
                    return portfolio;
                }

                // אם הגענו לכאן, ה-Cache לא טרי. ננקה אותו וניגש ל-GitHub.
                _memoryCache.Remove(PortfolioCacheKey);
            }

            // 3. אם ה-Cache לא קיים או נוקה - שלוף מחדש מ-GitHub
            var freshPortfolio = await _decorated.GetPortfolioAsync();

            // 4. שמור את הנתונים החדשים ב-Cache

            // שמור את תאריך הפעילות העדכני
            var lastActivity = await _decorated.GetLastActivityDateAsync();
            // שמור ל-10 דקות, זה רק לביצוע השוואה מהירה בפעם הבאה
            _memoryCache.Set(LastActivityDateCacheKey, lastActivity, TimeSpan.FromMinutes(10));

            // שמור את הפורטפוליו
            var cacheEntryOptions = new MemoryCacheEntryOptions()
                // הפורטפוליו יכול להיות שמור לטווח ארוך (שעה), כי אנו עושים אימות
                .SetAbsoluteExpiration(TimeSpan.FromHours(1));

            _memoryCache.Set(PortfolioCacheKey, freshPortfolio, cacheEntryOptions);

            return freshPortfolio;
        }

        // פונקציות אחרות שאינן דורשות Caching מועברות ישירות ל-Service המקורי
        public Task<IEnumerable<RepositoryItem>> SearchRepositoriesAsync(string repoName, string language, string userName)
        {
            return _decorated.SearchRepositoriesAsync(repoName, language, userName);
        }


        public Task<DateTimeOffset> GetLastActivityDateAsync()
        {
            // הפונקציה הזו מועברת ישירות למקור
            return _decorated.GetLastActivityDateAsync();
        }

    }
}
