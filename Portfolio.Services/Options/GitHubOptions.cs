using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Portfolio.Services.Options
{
    public class GitHubOptions
    {
        public const string SectionName = "GitHubSettings";

        public string AccessToken { get; set; }
        public string UserName { get; set; }
        public string UserAgent { get; set; }
    }
}
