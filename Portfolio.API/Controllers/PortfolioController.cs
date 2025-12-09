using Microsoft.AspNetCore.Mvc;
using Portfolio.Services.Interfaces;
using Portfolio.Services.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq; // חובה עבור .Any()

namespace Portfolio.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")] // הנתיב הראשי הוא: /api/Portfolio
    public class PortfolioController : ControllerBase
    {
        private readonly IGitHubService _gitHubService;

        public PortfolioController(IGitHubService gitHubService)
        {
            _gitHubService = gitHubService;
        }

        // 1. --- Endpoint לשליפת רפואים אישיים ---
        // הנתיב: /api/Portfolio/portfolio
        [HttpGet("portfolio")]
        [ProducesResponseType(typeof(IEnumerable<RepositoryItem>), 200)]
        public async Task<IActionResult> GetPortfolio()
        {
            var repositories = await _gitHubService.GetPortfolioAsync();
            return Ok(repositories);
        }

        // 2. --- Endpoint לשליפת תאריך פעילות אחרון ---
        // הנתיב: /api/Portfolio/last-activity
        [HttpGet("last-activity")]
        [ProducesResponseType(typeof(DateTimeOffset), 200)]
        public async Task<IActionResult> GetLastActivityDate()
        {
            var date = await _gitHubService.GetLastActivityDateAsync();
            return Ok(date);
        }


        // 3. --- Endpoint לחיפוש כללי ---
        [HttpGet("search")]
        [ProducesResponseType(typeof(IEnumerable<RepositoryItem>), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public async Task<IActionResult> SearchRepositories(
            [FromQuery] string? repoName,      // 🚨 תיקון: הוספנו סימן שאלה '?'
            [FromQuery] string? language = null,
            [FromQuery] string? userName = null)
        {
            // הלוגיקה הפנימית שלנו שבודקת חובה:
            if (string.IsNullOrEmpty(userName))
            {
                return BadRequest("חובה להזין שם משתמש (User Name) כדי לבצע חיפוש.");
            }

            try
            {
                // הקריאה לשירות נשארת אותו דבר
                var searchResults = await _gitHubService.SearchRepositoriesAsync(repoName, language, userName);

                if (searchResults == null || !searchResults.Any())
                {
                    return NotFound("לא נמצאו מאגרים עבור המשתמש והקריטריונים שהוגדרו.");
                }

                return Ok(searchResults);
            }
            catch (Exception ex)
            {
                // יש לוודא שמוסיפים את ה-using System;
                return StatusCode(500, $"An error occurred during search: {ex.Message}");
            }
        }
    }
}