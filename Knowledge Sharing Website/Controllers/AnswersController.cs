using Knowledge_Sharing_Website.Models;
using Knowledge_Sharing_Website.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Knowledge_Sharing_Website.Controllers
{
    public class AnswersController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;

        public AnswersController(KnowledgeSharingWebContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PostAnswer(AnswersViewModel model)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            if (ModelState.IsValid)
            {

                var answer = new Answer
                {
                    Content = model.Content,
                    QuestionId = model.QuestionId,
                    UserId = userId,
                };
                _context.Answers.Add(answer);
                await _context.SaveChangesAsync();

                _context.ActivityLogs.Add(new ActivityLog
                {
                    UserId = userId,
                    Action = "Answer Posted",
                    Description = $"Posted Answer: {model.Content}"
                });
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction("Details", "Questions", new { id = model.QuestionId });
        }

        [Authorize]
        public async Task<IActionResult> MyAnswers()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var myAnswers = await _context.Answers
                .Include(q => q.Question)
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .ToListAsync();

            return View(myAnswers);
        }
    }
}
