using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfolio.Services.Models
{
    public class RepositoryItem
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string HtmlUrl { get; set; }
        public string Homepage { get; set; } // קישור לאתר (אם יש)
        public DateTime LastCommitDate { get; set; }
        public int StargazersCount { get; set; } // מספר כוכבים
        public int PullRequestCount { get; set; } // מספר PRs פתוחים
        public List<string> Languages { get; set; } = new List<string>(); // שפות הקוד

    }
}
