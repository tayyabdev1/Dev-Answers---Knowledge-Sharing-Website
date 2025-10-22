using Knowledge_Sharing_Website.Models;
using Knowledge_Sharing_Website.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace Knowledge_Sharing_Website.Controllers
{
    public class ArticleController : Controller
    {
        private readonly KnowledgeSharingWebContext _context;

        public ArticleController(KnowledgeSharingWebContext context)
        {
            _context = context;
        }


        public IActionResult Index()
        {            
           var article = _context.Articles
               .OrderByDescending(a => a.CreatedAt)
               .Select(a => new ArticleViewModel
           {
                   ArticleId = a.ArticleId,
                   Title = a.Title,
                   Content = a.Content,
                   Category = a.Category,
                   CreatedAt = a.CreatedAt,
                   ImagePath1 = a.ImagePath1,
                   Summary = a.Summary
               }).ToList();
           return View(article);
        }

        [Authorize]
        [HttpGet]
        public IActionResult Create()
        {
            var model = new ArticleViewModel();
            return View(model);
        }


        // CREATE
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create(ArticleViewModel model, IFormFile? Image1, IFormFile? Image2)
        {
            string? imagePath1 = null;
            string? imagePath2 = null;

            // Save ImagePath1 (Thumbnail)
            if (Image1 != null)
            {
                var fileName = Guid.NewGuid() + Path.GetExtension(Image1.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ArticleImages", fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Image1.CopyToAsync(stream);
                }

                imagePath1 = "/ArticleImages/" + fileName;
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var article = new Article
            {
                Title = model.Title,
                Category = model.Category,
                Summary = model.Summary,
                Content = model.Content,
                CreatedAt = DateTime.Now,
                UserId = userId,
                ImagePath1 = imagePath1,
            };

            _context.Articles.Add(article);
            await _context.SaveChangesAsync();

            _context.ActivityLogs.Add(new ActivityLog
            {
                UserId = userId,
                Action = "Article Posted",
                Description = $"Posted Article: {model.Title}"
            });
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Article");
        }


        // UPLOAD ARTICLE image
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("No file uploaded");

            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
            var path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ArticleImages", fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var imageUrl = "/ArticleImages/" + fileName;
            return Json(new { location = imageUrl });
        }


        // ARTICLE DETAILS
        public IActionResult Details(int id)
        {
            var article = _context.Articles
                .Include(a => a.User)
                .FirstOrDefault(a => a.ArticleId == id);
            if (article == null)
            {
                return NotFound();
            }

            var mode = new ArticleViewModel
            {
                Title = article.Title,
                Content = article.Content,
                Category = article.Category,
                CreatedAt = article.CreatedAt,
                ImagePath1 = article.ImagePath1,
                Summary = article.Summary,
                User = article.User
            };

            return View(mode);
        }


        // MY ARTICLES
        [Authorize]
        public async Task<IActionResult> MyArticles()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var myArticles = await _context.Articles
                .Where(a => a.UserId == userId)
                .OrderByDescending(a => a.CreatedAt)
                .Select(a => new ArticleViewModel
                {
                    ArticleId = a.ArticleId,
                    Title = a.Title,
                    Content = a.Content,
                    Category = a.Category,
                    CreatedAt = a.CreatedAt,
                    ImagePath1 = a.ImagePath1,
                    Summary = a.Summary,
                    User = a.User
                }).ToListAsync();

            return View(myArticles);
        }


        // EDIT VIEW Render
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var article = await _context.Articles
                .FirstOrDefaultAsync(a => a.ArticleId == id && a.UserId == userId);

            if (article == null)
            {
                return NotFound();
            }
            var model = new ArticleViewModel
            {
                ArticleId = article.ArticleId,
                Title = article.Title,
                Content = article.Content,
                Category = article.Category,
                ImagePath1 = article.ImagePath1,
                Summary = article.Summary,
            };

            return View(model);
        }


        // EDIT ARTICLES
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Edit(ArticleViewModel model, IFormFile Image1)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var article = await _context.Articles.FirstOrDefaultAsync(a => a.ArticleId == model.ArticleId && a.UserId == userId);
            if (article == null) return NotFound();

            // Update fields
            article.Title = model.Title;
            article.Content = model.Content;
            article.Category = model.Category;
            article.Summary = model.Summary;
            article.CreatedAt = DateTime.Now;

            // Save new images if uploaded
            if (Image1 != null && Image1.Length > 0)
            {
                var fileName1 = Guid.NewGuid() + Path.GetExtension(Image1.FileName);
                var path1 = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/ArticleImages", fileName1);
                using var stream1 = new FileStream(path1, FileMode.Create);
                await Image1.CopyToAsync(stream1);
                article.ImagePath1 = "/ArticleImages/" + fileName1;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        // DELETE ARTICLES
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var articel = await _context.Articles.FirstOrDefaultAsync(a => a.ArticleId == id && a.UserId == userId);
            if (articel == null)
            {
                return NotFound();
            }
            _context.Articles.Remove(articel);
            await _context.SaveChangesAsync();

            return RedirectToAction("MyArticles", "Article");
        }

    }
}
