using Portfolio.Services; // נדרש כדי לגשת ל-GitHubService
using Portfolio.Services.Interfaces;
using Portfolio.Services.Options;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Services.Decorators; // אם לא קיים

namespace Portfolio.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            
            // הוספת using Portfolio.Services; אם חסר
            // הוספת using Microsoft.Extensions.DependencyInjection; אם חסר (עבור Decorate)

            // Add services to the container.
            // 1. הגדרת ה-Options Pattern (כמו בשלב 1)
            builder.Services.Configure<GitHubOptions>(
                builder.Configuration.GetSection(GitHubOptions.SectionName));

            // --- עדכון שלב 3: הוספת Caching ו-Decorator ---
            
            // 2. רישום שירות הזיכרון (MemoryCache)
            builder.Services.AddMemoryCache(); 
            
            // 3. רישום ה-Service באמצעות Decorator Pattern
            // במקום AddScoped פשוט, אנו משתמשים ב-Decorate:
            builder.Services
                .AddScoped<IGitHubService, GitHubService>()       // א. רשום את השירות המקורי
                .Decorate<IGitHubService, CachingGitHubService>(); // ב. עטוף אותו ב-Decorator

            // --------------------------------------------------
            
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}