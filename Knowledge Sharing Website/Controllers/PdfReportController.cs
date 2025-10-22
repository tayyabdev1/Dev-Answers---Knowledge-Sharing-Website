using Knowledge_Sharing_Website.Models;
using Knowledge_Sharing_Website.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System.Security.Claims;
using Rotativa.AspNetCore;

namespace Knowledge_Sharing_Website.Controllers
{
    public class PdfReportController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;
        
        public PdfReportController(KnowledgeSharingWebContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [Authorize]
        public async Task<IActionResult> GeneratePdfReport()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var user = await _context.Users.FindAsync(userId);

            var questionsCount = _context.Questions.Count(q => q.UserId == userId);
            var answersCount = _context.Answers.Count(a => a.UserId == userId);
            var articlesCount = _context.Articles.Count(r => r.UserId == userId);
            var recentActivities = _context.ActivityLogs
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.Timestamp)
                .Take(5)
                .Select(a => $"{a.Action} - {a.Description} - {a.Timestamp: dd MMM yyyy HH:mm}")
                .ToList();

            var model = new PdfReportsViewModel
            {
                Username = user.FullName,
                Email = user.Email,
                GitHubUsername = user.GitHubUsername,
                Bio = user.Bio,
                QuestionsAsked = questionsCount,
                AnswersGiven = answersCount,
                TutorialsShared = articlesCount,
                RecentActivities = recentActivities,
                GeneratedAt = DateTime.Now
            };

            var fileName = $"UserReport_{userId}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/GeneratedReports", fileName);

            if (!Directory.Exists(Path.GetDirectoryName(filePath)))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            }

            var pdf = new ViewAsPdf("Report", model)
            {
                FileName = fileName,
                SaveOnServerPath = filePath
            };

            _context.Pdfreports.Add(new Pdfreport
            {
                UserId = userId,
                FileName = fileName,
                GeneratedAt = DateTime.Now,
            });
            await _context.SaveChangesAsync();

            return pdf;
        }
    }
}
