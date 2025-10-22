using Knowledge_Sharing_Website.Models;
using Knowledge_Sharing_Website.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Markdig;

namespace Knowledge_Sharing_Website.Controllers
{
    public class QuestionsController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;

        public QuestionsController(KnowledgeSharingWebContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var data = _context.Questions
                .Include(q => q.Answers)
                .Include(u => u.User)
                .ToList();
            return View(data);
        }


        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var question = await _context.Questions
                .Include(q => q.User)
                .Include(q => q.Answers)
                    .ThenInclude(a => a.User)
                .FirstOrDefaultAsync(q => q.QuestionId == id);

            if (question == null)
            {
                return NotFound();
            }

            var parsedHtml = Markdown.ToHtml(question.Description ?? "");
            ViewBag.ParsedContent = parsedHtml;

            var answersViewModel = new AnswersViewModel { QuestionId = id };
            var model = Tuple.Create(question, answersViewModel);
            return View(model);
        }


        // CREATE
        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(QuestionsViewModel model)
        {
            foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
            {
                Console.WriteLine(error.ErrorMessage);
            }

            if (ModelState.IsValid)
            {
                var email = User.FindFirstValue(ClaimTypes.Email);
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                
                var question = new Question
                {
                    UserId = userId,
                    Title = model.Title,
                    Description = model.Description,
                    Tags = model.Tags,
                };
                _context.Questions.Add(question);
                await _context.SaveChangesAsync();

                _context.ActivityLogs.Add(new ActivityLog
                {
                    UserId = userId,
                    Action = "Question Posted",
                    Description = $"Posted Question: {model.Title}"
                });
                await _context.SaveChangesAsync();

                return RedirectToAction("Index", "Home");
            }
            return View(model);
        }
        
        
        // MY QUESTIONS

        [Authorize]
        public async Task<IActionResult> MyQuestions()
        {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var myQuestion = await _context.Questions
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.CreatedAt)
                .Select(q => new QuestionsViewModel
                {
                    QuestionId = q.QuestionId,
                    Title = q.Title,
                    Description = q.Description,
                    Tags = q.Tags,
                    CreatedAt = q.CreatedAt,
                    User = q.User,
                }).ToListAsync();

            return View(myQuestion);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var question = await _context.Questions
                .FirstOrDefaultAsync(q => q.QuestionId == id && q.UserId == userId);
            if (question == null)
            {
                return NotFound();
            }

            _context.Questions.Remove(question);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyQuestions", "Questions");
        }

        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var question = await _context.Questions
                .FirstOrDefaultAsync(q => q.QuestionId == id && q.UserId == userId);

            if (question == null)
            {
                return NotFound();
            }
            var model = new QuestionsViewModel
            {
                QuestionId = question.QuestionId,
                Title = question.Title,
                Description = question.Description,
                Tags = question.Tags
            };

            return View(model);
        }

        [Authorize]
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, QuestionsViewModel model)
        {
            if (id != model.QuestionId)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    var question = await _context.Questions.FindAsync(id);
                    if (question == null || question.UserId != int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)))
                        return Unauthorized();

                    question.Title = model.Title;
                    question.Description = model.Description;
                    question.Tags = model.Tags;

                    _context.Update(question);
                    await _context.SaveChangesAsync();
                    return RedirectToAction("MyQuestions");

                }
                catch(DbUpdateConcurrencyException)
                {
                    return BadRequest("Error while updating model");
                }
            }

            return View(model);
        }
    }
}
