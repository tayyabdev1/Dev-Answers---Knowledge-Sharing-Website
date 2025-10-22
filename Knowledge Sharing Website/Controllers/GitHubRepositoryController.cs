using Knowledge_Sharing_Website.Models;
using Knowledge_Sharing_Website.Services;
using Knowledge_Sharing_Website.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Knowledge_Sharing_Website.Controllers
{
    public class GitHubRepositoryController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;
        private readonly GitHubService _gitHubService;

        public GitHubRepositoryController(KnowledgeSharingWebContext context)
        {
            _context = context;
            _gitHubService = new GitHubService();
        }


        // This use to display all Repos
        public IActionResult ShowAllRepos()
        {
            var repos = _context.GitHubRepositories
                .Select(r => new GitHubReposViewModel
                {
                    RepoId = r.RepoId,
                    UserId = r.UserId,
                    RepoName = r.RepoName,
                    RepoUrl = r.RepoUrl,
                    Stars = r.Stars,
                    LastSyncedAt = r.LastSyncedAt,
                }).ToList();
            return View(repos);
        }

        // This use to display Personal repos
        public IActionResult Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var repos = _context.GitHubRepositories
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.LastSyncedAt)
                .ToList();

            return View(repos);
        }

        [Authorize]
        public async Task<IActionResult> SyncRepos()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            //Fetch Github Username from database
            var user = _context.Users.FirstOrDefault(u => u.UserId == userId);
            if (user == null || string.IsNullOrEmpty(user.GitHubUsername))
            {
                TempData["Error"] = "GitHub username is missing in your profile.";
                return RedirectToAction("Index");
            }

            var repos = await _gitHubService.GetGitHubReposAsync(user.GitHubUsername);

            foreach (var repo in repos)
            {
                bool exists = _context.GitHubRepositories.Any(r =>
                    r.RepoUrl == repo.HtmlUrl && r.UserId == userId);
                if (!exists)
                {
                    var newRepo = new GitHubRepository
                    {
                        UserId = userId,
                        RepoName = repo.Name,
                        RepoUrl = repo.HtmlUrl,
                        Description = repo.Description,
                        Stars = int.TryParse(repo.StargazersCount, out var stars) ? stars : (int?)null,
                        LastSyncedAt = DateTime.TryParse(repo.UpdatedAt, out var updated) ? updated : (DateTime?)null,
                        Thumbnail = "/images/github-icon.png" // Optional default
                    };

                    _context.GitHubRepositories.Add(newRepo);
                }
            }
            await _context.SaveChangesAsync();

            TempData["Success"] = "GitHub repositories synced successfully.";
            return RedirectToAction("Index");

        }
    }
}
